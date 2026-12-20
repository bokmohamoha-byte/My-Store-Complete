using System.Diagnostics;
using System.IO;
using System.Net.Http;
using SupermarketPos.Application.Abstractions;

namespace SupermarketPos.Wpf.Common;

public sealed class LanSnapshotWorker
{
    private readonly ILanPosClient _client;
    private readonly string _snapshotPath;

    public string SnapshotPath => _snapshotPath;
    public string Status { get; private set; } = "Waiting for first host snapshot.";

    public LanSnapshotWorker(ILanPosClient client, string snapshotPath)
    {
        _client = client;
        _snapshotPath = snapshotPath;
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(2));
        do
        {
            await TakeSnapshotAsync(cancellationToken);
            try
            {
                if (!await timer.WaitForNextTickAsync(cancellationToken))
                {
                    return;
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return;
            }
        }
        while (!cancellationToken.IsCancellationRequested);
    }

    private async Task TakeSnapshotAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _client.DownloadSnapshotAsync(_snapshotPath, cancellationToken);
            Status = $"Last host snapshot: {DateTime.Now:G}";
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (HttpRequestException exception)
        {
            PublishError(exception);
        }
        catch (IOException exception)
        {
            PublishError(exception);
        }
        catch (UnauthorizedAccessException exception)
        {
            PublishError(exception);
        }
    }

    private void PublishError(Exception exception)
    {
        string message = $"Host snapshot failed: {exception}";
        Trace.TraceError(message);
        Status = message;
    }
}
