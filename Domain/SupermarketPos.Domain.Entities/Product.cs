using SupermarketPos.Domain.Common;

namespace SupermarketPos.Domain.Entities;

public sealed class Product
{
	public int Id { get; private set; }

	public string Barcode { get; private set; } = string.Empty;

	public string Name { get; private set; } = string.Empty;

	public decimal UnitPrice { get; private set; }

	public decimal VatRate { get; private set; }

	public Unit Unit { get; private set; }

	public decimal StockQuantity { get; private set; }

	public int CategoryId { get; private set; }

	public Category? Category { get; private set; }

	public string? ImagePath { get; private set; }

	private Product()
	{
	}

	public Product(string barcode, string name, decimal unitPrice, decimal vatRate, Unit unit, decimal stockQuantity, int categoryId)
	{
		SetBarcode(barcode);
		SetName(name);
		SetPrice(unitPrice);
		SetVatRate(vatRate);
		Unit = unit;
		if (stockQuantity < 0m)
		{
			throw new DomainException("Stock cannot start negative.");
		}
		StockQuantity = stockQuantity;
		CategoryId = categoryId;
	}

	public static Product CreateCatalogSnapshot(int id, string barcode, string name, decimal unitPrice, decimal vatRate, Unit unit, decimal stockQuantity, int categoryId, string categoryName)
	{
		return new Product(barcode, name, unitPrice, vatRate, unit, stockQuantity, categoryId)
		{
			Id = id,
			Category = Category.CreateCatalogSnapshot(categoryId, categoryName)
		};
	}

	public void DecreaseStock(decimal qty)
	{
		if (qty <= 0m)
		{
			throw new DomainException("Quantity must be positive.");
		}
		if (qty > StockQuantity)
		{
			throw new InsufficientStockException(Name, StockQuantity, qty);
		}
		StockQuantity -= qty;
	}

	public void Restock(decimal qty)
	{
		if (qty <= 0m)
		{
			throw new DomainException("Restock quantity must be positive.");
		}
		StockQuantity += qty;
	}

	public void SetStock(decimal qty)
	{
		if (qty < 0m)
		{
			throw new DomainException("Stock cannot be negative.");
		}
		StockQuantity = qty;
	}

	public void SetBarcode(string barcode)
	{
		if (string.IsNullOrWhiteSpace(barcode))
		{
			throw new DomainException("Barcode cannot be empty.");
		}
		Barcode = barcode.Trim();
	}

	public void SetName(string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new DomainException("Product name cannot be empty.");
		}
		Name = name.Trim();
	}

	public void SetPrice(decimal unitPrice)
	{
		if (unitPrice < 0m)
		{
			throw new DomainException("Price cannot be negative.");
		}
		UnitPrice = Money.Round2(unitPrice);
	}

	public void SetVatRate(decimal vatRate)
	{
		if (vatRate < 0m || vatRate > 1m)
		{
			throw new DomainException("VAT rate must be between 0 and 1 (e.g. 0.20 for 20%).");
		}
		VatRate = vatRate;
	}

	public void SetUnit(Unit unit)
	{
		Unit = unit;
	}

	public void SetCategory(int categoryId)
	{
		CategoryId = categoryId;
	}

	public void SetImagePath(string? imagePath)
	{
		ImagePath = (string.IsNullOrWhiteSpace(imagePath) ? null : imagePath.Trim());
	}
}
