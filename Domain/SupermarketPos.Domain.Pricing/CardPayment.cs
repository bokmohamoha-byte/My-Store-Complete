using SupermarketPos.Domain.Common;

namespace SupermarketPos.Domain.Pricing;

public sealed class CardPayment : Payment
{
	public override string Method => "CARD";

	public CardPayment(decimal total)
	{
		if (total < 0m)
		{
			throw new DomainException("Total cannot be negative.");
		}
		base.Amount = Money.Round2(total);
	}
}
