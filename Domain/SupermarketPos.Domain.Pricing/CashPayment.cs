using SupermarketPos.Domain.Common;

namespace SupermarketPos.Domain.Pricing;

public sealed class CashPayment : Payment
{
	public decimal Tendered { get; }

	public decimal Change { get; }

	public override string Method => "CASH";

	public CashPayment(decimal total, decimal tendered)
	{
		if (total < 0m)
		{
			throw new DomainException("Total cannot be negative.");
		}
		if (tendered < total)
		{
			throw new DomainException("Insufficient cash tendered.");
		}
		base.Amount = Money.Round2(total);
		Tendered = Money.Round2(tendered);
		Change = Money.Round2(tendered - total);
	}
}
