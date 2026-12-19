using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using QuestPDF.Fluent;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Infrastructure.Documents;

public sealed class ShelfLabelService : IShelfLabelService
{
	private readonly ISettingsRepository _settings;

	public ShelfLabelService(ISettingsRepository settings)
	{
		_settings = settings;
	}

	public async Task<byte[]> RenderPdfAsync(IReadOnlyList<Product> products, CancellationToken ct = default(CancellationToken))
	{
		AppSettings appSettings = await _settings.GetAsync(ct);
		return new ShelfLabelDocument(products, appSettings.StoreName, appSettings.Language).GeneratePdf();
	}

	public async Task SavePdfAsync(IReadOnlyList<Product> products, string path, CancellationToken ct = default(CancellationToken))
	{
		await File.WriteAllBytesAsync(path, await RenderPdfAsync(products, ct), ct);
	}
}
