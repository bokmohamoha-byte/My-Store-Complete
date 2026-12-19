using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Application.Abstractions;

public interface IInventoryService
{
	Task RestockAsync(int productId, decimal quantity, CancellationToken ct = default(CancellationToken));

	Task AdjustStockAsync(int productId, decimal newQuantity, CancellationToken ct = default(CancellationToken));

	Task<IReadOnlyList<Product>> GetLowStockAsync(CancellationToken ct = default(CancellationToken));
}
