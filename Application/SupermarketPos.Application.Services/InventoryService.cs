using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Domain.Common;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Application.Services;

public sealed class InventoryService : IInventoryService
{
	private readonly IProductRepository _products;

	private readonly ISettingsRepository _settings;

	private readonly IUnitOfWork _uow;

	public InventoryService(IProductRepository products, ISettingsRepository settings, IUnitOfWork uow)
	{
		_products = products;
		_settings = settings;
		_uow = uow;
	}

	public async Task RestockAsync(int productId, decimal quantity, CancellationToken ct = default(CancellationToken))
	{
		((await _products.GetByIdAsync(productId, ct)) ?? throw new DomainException("Product not found.")).Restock(quantity);
		await _uow.SaveChangesAsync(ct);
	}

	public async Task AdjustStockAsync(int productId, decimal newQuantity, CancellationToken ct = default(CancellationToken))
	{
		((await _products.GetByIdAsync(productId, ct)) ?? throw new DomainException("Product not found.")).SetStock(newQuantity);
		await _uow.SaveChangesAsync(ct);
	}

	public async Task<IReadOnlyList<Product>> GetLowStockAsync(CancellationToken ct = default(CancellationToken))
	{
		AppSettings appSettings = await _settings.GetAsync(ct);
		return await _products.GetLowStockAsync(appSettings.LowStockThreshold, ct);
	}
}
