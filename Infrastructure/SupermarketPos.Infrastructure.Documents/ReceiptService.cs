using System.IO;
using System.Threading;
using System.Threading.Tasks;
using QuestPDF.Fluent;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Infrastructure.Documents;

public sealed class ReceiptService : IReceiptService
{
	private readonly ISettingsRepository _settings;

	public ReceiptService(ISettingsRepository settings)
	{
		_settings = settings;
	}

	public async Task<byte[]> RenderPdfAsync(Sale sale, CancellationToken ct = default(CancellationToken))
	{
		return new ReceiptDocument(sale, await _settings.GetAsync(ct)).GeneratePdf();
	}

	public async Task SavePdfAsync(Sale sale, string path, CancellationToken ct = default(CancellationToken))
	{
		await File.WriteAllBytesAsync(path, await RenderPdfAsync(sale, ct), ct);
	}
}
