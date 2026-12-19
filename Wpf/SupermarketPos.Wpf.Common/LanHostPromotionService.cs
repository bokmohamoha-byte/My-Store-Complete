using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace SupermarketPos.Wpf.Common;

public sealed class LanHostPromotionService
{
	public async Task<string> PromoteAsync(string snapshotPath, string currentHostUrl, string token, string backupToken, string hostExecutable, CancellationToken ct = default)
	{
		if (!File.Exists(snapshotPath))
		{
			throw new FileNotFoundException("No host snapshot exists on this PC yet.", snapshotPath);
		}

		if (string.IsNullOrWhiteSpace(token) || token.Length < 32)
		{
			throw new InvalidOperationException("The saved LAN host token is missing or invalid.");
		}

		if (string.IsNullOrWhiteSpace(backupToken) || backupToken.Length < 32)
		{
			throw new InvalidOperationException("The saved host snapshot token is missing or invalid.");
		}

		if (!File.Exists(hostExecutable))
		{
			throw new FileNotFoundException("The LAN host executable must be installed beside this app or configured with POS_LAN_HOST_EXECUTABLE.", hostExecutable);
		}

		Uri oldHost = new(currentHostUrl);
		int port = oldHost.Port;
		using TcpClient portProbe = new();
		try
		{
			await portProbe.ConnectAsync(IPAddress.Loopback, port, ct);
			throw new InvalidOperationException($"Port {port} is already in use on this PC. Shut down the old host before promoting this computer.");
		}
		catch (SocketException)
		{
		}

		string promotedDatabase = Path.Combine(
			Path.GetDirectoryName(Path.GetFullPath(snapshotPath))!,
			$"pos-promoted-{DateTime.UtcNow:yyyyMMddHHmmss}.db");
		File.Copy(snapshotPath, promotedDatabase);

		ProcessStartInfo startInfo = new(hostExecutable)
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

		using HttpClient healthClient = new() { Timeout = TimeSpan.FromSeconds(2) };
		string healthUrl = $"http://127.0.0.1:{port}/health";
		for (int attempt = 0; attempt < 20; attempt++)
		{
			ct.ThrowIfCancellationRequested();
			if (process.HasExited)
			{
				throw new InvalidOperationException("The promoted host exited during startup. Check the host console for its error.");
			}

			try
			{
				using HttpResponseMessage response = await healthClient.GetAsync(healthUrl, ct);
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
			catch (TaskCanceledException) when (!ct.IsCancellationRequested)
			{
			}

			await Task.Delay(TimeSpan.FromMilliseconds(500), ct);
		}

		throw new InvalidOperationException("The promoted host did not become healthy within 10 seconds.");
	}
}
