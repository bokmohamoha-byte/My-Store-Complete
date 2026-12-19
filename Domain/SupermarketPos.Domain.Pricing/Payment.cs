namespace SupermarketPos.Domain.Pricing;

public abstract class Payment
{
	public decimal Amount { get; protected set; }

	public abstract string Method { get; }
}
