using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Application.Abstractions;

public interface IShelfLabelService
{
	Task<byte[]> RenderPdfAsync(IReadOnlyList<Product> products, CancellationToken ct = default(CancellationToken));

	Task SavePdfAsync(IReadOnlyList<Product> products, string path, CancellationToken ct = default(CancellationToken));
}
