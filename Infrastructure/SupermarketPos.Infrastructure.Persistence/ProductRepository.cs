using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Domain.Common;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Infrastructure.Persistence;

public sealed class ProductRepository : IProductRepository
{
	private readonly PosDbContext _db;

	public ProductRepository(PosDbContext db)
	{
		_db = db;
	}

	public Task<Product?> GetByIdAsync(int id, CancellationToken ct = default(CancellationToken))
	{
		return _db.Products.Include((Product p) => p.Category).FirstOrDefaultAsync((Product p) => p.Id == id, ct);
	}

	public Task<Product?> GetByBarcodeAsync(string barcode, CancellationToken ct = default(CancellationToken))
	{
		return _db.Products.Include((Product p) => p.Category).FirstOrDefaultAsync((Product p) => p.Barcode == barcode, ct);
	}

	public async Task<bool> TryDeductStockAsync(int id, decimal quantity, CancellationToken ct = default(CancellationToken))
	{
		if (quantity <= 0m)
		{
			throw new DomainException("Quantity must be positive.");
		}

		int affected = await _db.Database.ExecuteSqlInterpolatedAsync(
			$"UPDATE Products SET StockQuantity = CAST(StockQuantity AS REAL) - CAST({(double)quantity} AS REAL) WHERE Id = {id} AND CAST(StockQuantity AS REAL) >= CAST({(double)quantity} AS REAL)",
			ct);
		if (affected != 1)
		{
			return false;
		}

		Product? trackedProduct = _db.ChangeTracker.Entries<Product>()
			.Where(entry => entry.Entity.Id == id)
			.Select(entry => entry.Entity)
			.FirstOrDefault();
		if (trackedProduct is not null)
		{
			decimal updatedStock = await _db.Products
				.AsNoTracking()
				.Where(product => product.Id == id)
				.Select(product => product.StockQuantity)
				.SingleAsync(ct);
			trackedProduct.SetStock(updatedStock);
		}

		return true;
	}

	public async Task<Product?> GetByPluAsync(string plu, CancellationToken ct = default(CancellationToken))
	{
		return (await _db.Products.Include((Product p) => p.Category).ToListAsync(ct)).FirstOrDefault((Product p) => p.Barcode.Length == 13 && p.Barcode[0] == '2' && p.Barcode.Substring(2, 5) == plu);
	}

	public async Task<IReadOnlyList<Product>> SearchByNameAsync(string term, CancellationToken ct = default(CancellationToken))
	{
		term = (term ?? string.Empty).Trim();
		return await (from p in _db.Products.Include((Product p) => p.Category)
			where EF.Functions.Like(p.Name, $"%{term}%") || p.Barcode.StartsWith(term)
			orderby p.Name
			select p).ToListAsync(ct);
	}

	public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default(CancellationToken))
	{
		return await (from p in _db.Products.Include((Product p) => p.Category)
			orderby p.Name
			select p).ToListAsync(ct);
	}

	public async Task<IReadOnlyList<Product>> GetByCategoryAsync(int categoryId, CancellationToken ct = default(CancellationToken))
	{
		return await (from p in _db.Products.Include((Product p) => p.Category)
			where p.CategoryId == categoryId
			orderby p.Name
			select p).ToListAsync(ct);
	}

	public async Task<IReadOnlyList<Product>> GetLowStockAsync(decimal threshold, CancellationToken ct = default(CancellationToken))
	{
		return (from p in await _db.Products.Include((Product p) => p.Category).ToListAsync(ct)
			where p.StockQuantity <= threshold
			orderby p.StockQuantity
			select p).ToList();
	}

	public async Task AddAsync(Product product, CancellationToken ct = default(CancellationToken))
	{
		await _db.Products.AddAsync(product, ct);
	}

	public void Remove(Product product)
	{
		_db.Products.Remove(product);
	}
}
