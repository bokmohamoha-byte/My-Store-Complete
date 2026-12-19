using SupermarketPos.Domain.Common;

namespace SupermarketPos.Domain.Entities;

public sealed class SaleLine
{
	public int Id { get; private set; }

	public int SaleId { get; private set; }

	public int ProductId { get; private set; }

	public string Barcode { get; private set; } = string.Empty;

	public string Name { get; private set; } = string.Empty;

	public decimal UnitPrice { get; private set; }

	public decimal VatRate { get; private set; }

	public decimal Quantity { get; private set; }

	public string? DiscountDescription { get; private set; }

	public decimal LineGross { get; private set; }

	public decimal NetAmount => Money.Round2(LineGross / (1m + VatRate));

	public decimal VatAmount => Money.Round2(LineGross - NetAmount);

	private SaleLine()
	{
	}

	public SaleLine(int productId, string barcode, string name, decimal unitPrice, decimal vatRate, decimal quantity, string? discountDescription, decimal lineGross)
	{
		ProductId = productId;
		Barcode = barcode;
		Name = name;
		UnitPrice = Money.Round2(unitPrice);
		VatRate = vatRate;
		Quantity = quantity;
		DiscountDescription = discountDescription;
		LineGross = Money.Round2(lineGross);
	}
}
