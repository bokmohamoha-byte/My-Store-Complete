using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SupermarketPos.Application.Abstractions;

namespace SupermarketPos.Wpf.Common;

public sealed class LanPosHttpClient : ILanPosClient, IDisposable
{
	private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
	private readonly HttpClient _http;

	public LanPosHttpClient(string baseAddress, string token, string? backupToken = null)
	{
		_http = new HttpClient
		{
			BaseAddress = new Uri(baseAddress.EndsWith("/", StringComparison.Ordinal) ? baseAddress : baseAddress + "/"),
			Timeout = TimeSpan.FromSeconds(15)
		};
		_http.DefaultRequestHeaders.Add("X-POS-Token", token);
		if (!string.IsNullOrWhiteSpace(backupToken))
		{
			_http.DefaultRequestHeaders.Add("X-POS-Backup-Token", backupToken);
		}
	}

	public async Task<LanCatalogDto> GetCatalogAsync(CancellationToken ct = default)
	{
		using HttpResponseMessage response = await _http.GetAsync("api/catalog", ct);
		await EnsureSuccessAsync(response, ct);
		return await response.Content.ReadFromJsonAsync<LanCatalogDto>(JsonOptions, ct)
			?? throw new InvalidOperationException("The host returned an empty product catalog.");
	}

	public async Task<LanCheckoutResult> CheckoutAsync(LanSaleRequest request, CancellationToken ct = default)
	{
		using HttpResponseMessage response = await _http.PostAsJsonAsync("api/sales", request, JsonOptions, ct);
		await EnsureSuccessAsync(response, ct);
		LanSaleResponse sale = await response.Content.ReadFromJsonAsync<LanSaleResponse>(JsonOptions, ct)
			?? throw new InvalidOperationException("The host returned an empty sale response.");
		byte[]? receipt = sale.ReceiptPdfBase64 is null ? null : Convert.FromBase64String(sale.ReceiptPdfBase64);
		return new LanCheckoutResult(sale, receipt);
	}

	public async Task DownloadSnapshotAsync(string destinationPath, CancellationToken ct = default)
	{
		string fullPath = Path.GetFullPath(destinationPath);
		string directory = Path.GetDirectoryName(fullPath)
			?? throw new InvalidOperationException("The snapshot path must include a directory.");
		Directory.CreateDirectory(directory);

		string temporaryPath = fullPath + "." + Guid.NewGuid().ToString("N") + ".download";
		try
		{
			using HttpResponseMessage response = await _http.GetAsync("api/backup", HttpCompletionOption.ResponseHeadersRead, ct);
			await EnsureSuccessAsync(response, ct);
			await using (Stream source = await response.Content.ReadAsStreamAsync(ct))
			await using (FileStream destination = new(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true))
			{
				await source.CopyToAsync(destination, ct);
				await destination.FlushAsync(ct);
			}

			await using (FileStream snapshot = new(temporaryPath, FileMode.Open, FileAccess.Read, FileShare.Read))
			{
				byte[] header = new byte[16];
				int bytesRead = await snapshot.ReadAsync(header, ct);
				if (bytesRead != header.Length || !header.AsSpan().SequenceEqual(Encoding.ASCII.GetBytes("SQLite format 3\0")))
				{
					throw new InvalidDataException("The host returned an invalid SQLite snapshot.");
				}
			}

			File.Move(temporaryPath, fullPath, overwrite: true);
		}
		finally
		{
			if (File.Exists(temporaryPath))
			{
				File.Delete(temporaryPath);
			}
		}
	}

	public void Dispose()
	{
		_http.Dispose();
	}

	private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken ct)
	{
		if (response.IsSuccessStatusCode)
		{
			return;
		}

		string body = await response.Content.ReadAsStringAsync(ct);
		string message = body;
		try
		{
			using JsonDocument document = JsonDocument.Parse(body);
			if (document.RootElement.TryGetProperty("detail", out JsonElement detail))
			{
				message = detail.GetString() ?? body;
			}
		}
		catch (JsonException)
		{
		}

		throw new HttpRequestException(
			$"LAN host returned {(int)response.StatusCode} ({response.ReasonPhrase}): {message}",
			null,
			response.StatusCode);
	}
}
