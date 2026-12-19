using System.Threading;
using System.Threading.Tasks;
using SupermarketPos.Application.Dtos;

namespace SupermarketPos.Application.Abstractions;

public interface IReportPdfService
{
	Task<byte[]> RenderPdfAsync(SalesReport report, CancellationToken ct = default(CancellationToken));

	Task SavePdfAsync(SalesReport report, string path, CancellationToken ct = default(CancellationToken));
}
