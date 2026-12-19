using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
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

	public async Task RunAsync(CancellationToken ct)
	{
		using PeriodicTimer timer = new(TimeSpan.FromMinutes(2));
		while (!ct.IsCancellationRequested)
		{
			await TakeSnapshotAsync(ct);
			try
			{
				if (!await timer.WaitForNextTickAsync(ct))
				{
					return;
				}
			}
			catch (OperationCanceledException) when (ct.IsCancellationRequested)
			{
				return;
			}
		}
	}

	private async Task TakeSnapshotAsync(CancellationToken ct)
	{
		try
		{
			await _client.DownloadSnapshotAsync(_snapshotPath, ct);
			PublishStatus($"Last host snapshot: {DateTime.Now:G}");
		}
		catch (OperationCanceledException) when (ct.IsCancellationRequested)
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
		string message = $"Host snapshot failed: {exception.Message}";
		Trace.TraceError(message);
		PublishStatus(message);
	}

	private void PublishStatus(string message)
	{
		Status = message;
	}
}
