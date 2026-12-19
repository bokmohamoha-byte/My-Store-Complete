using System;
using SupermarketPos.Domain.Common;

namespace SupermarketPos.Domain.Pricing;

public sealed class FixedAmountDiscount : Discount
{
	public decimal Amount { get; }

	public FixedAmountDiscount(decimal amount)
	{
		if (amount <= 0m)
		{
			throw new DomainException("Fixed discount amount must be positive.");
		}
		Amount = Money.Round2(amount);
	}

	public override decimal Apply(decimal gross)
	{
		return Math.Max(0m, Money.Round2(gross - Amount));
	}

	public override string Describe()
	{
		return $"-{Amount:0.00}{"دج"}";
	}
}
