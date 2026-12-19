using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Application.Abstractions;

public interface IProductRepository
{
	Task<Product?> GetByIdAsync(int id, CancellationToken ct = default(CancellationToken));

	Task<Product?> GetByBarcodeAsync(string barcode, CancellationToken ct = default(CancellationToken));

	Task<Product?> GetByPluAsync(string plu, CancellationToken ct = default(CancellationToken));

	Task<bool> TryDeductStockAsync(int id, decimal quantity, CancellationToken ct = default(CancellationToken));

	Task<IReadOnlyList<Product>> SearchByNameAsync(string term, CancellationToken ct = default(CancellationToken));

	Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default(CancellationToken));

	Task<IReadOnlyList<Product>> GetByCategoryAsync(int categoryId, CancellationToken ct = default(CancellationToken));

	Task<IReadOnlyList<Product>> GetLowStockAsync(decimal threshold, CancellationToken ct = default(CancellationToken));

	Task AddAsync(Product product, CancellationToken ct = default(CancellationToken));

	void Remove(Product product);
}
