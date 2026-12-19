using System.IO;
using System.Threading;
using System.Threading.Tasks;
using QuestPDF.Fluent;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Application.Dtos;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Infrastructure.Documents;

public sealed class ReportPdfService : IReportPdfService
{
	private readonly ISettingsRepository _settings;

	public ReportPdfService(ISettingsRepository settings)
	{
		_settings = settings;
	}

	public async Task<byte[]> RenderPdfAsync(SalesReport report, CancellationToken ct = default(CancellationToken))
	{
		AppSettings appSettings = await _settings.GetAsync(ct);
		return new ReportDocument(report, appSettings.StoreName, appSettings.Language).GeneratePdf();
	}

	public async Task SavePdfAsync(SalesReport report, string path, CancellationToken ct = default(CancellationToken))
	{
		await File.WriteAllBytesAsync(path, await RenderPdfAsync(report, ct), ct);
	}
}
