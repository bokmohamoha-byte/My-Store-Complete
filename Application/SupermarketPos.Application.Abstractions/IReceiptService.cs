using System.Threading;
using System.Threading.Tasks;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Application.Abstractions;

public interface IReceiptService
{
	Task<byte[]> RenderPdfAsync(Sale sale, CancellationToken ct = default(CancellationToken));

	Task SavePdfAsync(Sale sale, string path, CancellationToken ct = default(CancellationToken));
}
