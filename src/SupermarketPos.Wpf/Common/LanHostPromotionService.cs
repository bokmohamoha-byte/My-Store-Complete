using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;

namespace SupermarketPos.Wpf.Common;

public sealed class LanHostPromotionService
{
    public async Task<string> PromoteAsync(
        string snapshotPath,
        string currentHostUrl,
        string token,
        string backupToken,
        string hostExecutable,
        CancellationToken cancellationToken = default)
    {
        if (!File.Exists(snapshotPath))
        {
            throw new FileNotFoundException("No host snapshot exists on this PC yet.", snapshotPath);
        }

        if (string.IsNullOrWhiteSpace(token) || token.Length < 32)
        {
            throw new InvalidOperationException("The LAN host token is missing or invalid.");
        }

        if (string.IsNullOrWhiteSpace(backupToken) || backupToken.Length < 32)
        {
            throw new InvalidOperationException("The host snapshot token is missing or invalid.");
        }

        if (!File.Exists(hostExecutable))
        {
            throw new FileNotFoundException("The LAN host executable must be installed beside this app.", hostExecutable);
        }

        var oldHost = new Uri(currentHostUrl);
        int port = oldHost.Port;
        using (var portProbe = new TcpClient())
        {
            try
            {
                await portProbe.ConnectAsync(IPAddress.Loopback, port, cancellationToken);
                throw new InvalidOperationException($"Port {port} is already in use. Shut down the old host before promoting this computer.");
            }
            catch (SocketException)
            {
            }
        }

        string databaseDirectory = Path.GetDirectoryName(Path.GetFullPath(snapshotPath))
            ?? throw new InvalidOperationException("Could not determine the snapshot directory.");
        string promotedDatabase = Path.Combine(databaseDirectory, $"pos-promoted-{DateTime.UtcNow:yyyyMMddHHmmss}.db");
        File.Copy(snapshotPath, promotedDatabase);

        var startInfo = new ProcessStartInfo(hostExecutable)
        {
            UseShellExecute = false,
            CreateNoWindow = false
        };
        startInfo.Environment["POS_HOST_TOKEN"] = token;
        startInfo.Environment["POS_BACKUP_TOKEN"] = backupToken;
        startInfo.Environment["POS_DB_PATH"] = promotedDatabase;
        startInfo.Environment["POS_HOST_URLS"] = $"http://0.0.0.0:{port}";

        using Process process = Process.Start(startInfo)
            ?? throw new InvalidOperationException("Windows could not start the LAN host process.");
        using var healthClient = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
        string healthUrl = $"http://127.0.0.1:{port}/health";

        for (int attempt = 0; attempt < 20; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (process.HasExited)
            {
                throw new InvalidOperationException("The promoted host exited during startup. Check its console for the error.");
            }

            try
            {
                using HttpResponseMessage response = await healthClient.GetAsync(healthUrl, cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    string hostAddress = Dns.GetHostAddresses(Dns.GetHostName())
                        .FirstOrDefault(address => address.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(address))
                        ?.ToString() ?? "127.0.0.1";
                    return $"http://{hostAddress}:{port}";
                }
            }
            catch (HttpRequestException)
            {
            }
            catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
            }

            await Task.Delay(TimeSpan.FromMilliseconds(500), cancellationToken);
        }

        throw new InvalidOperationException("The promoted host did not become healthy within 10 seconds.");
    }
}
