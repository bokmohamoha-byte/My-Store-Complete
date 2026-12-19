namespace SupermarketPos.Domain.Pricing;

public abstract class Discount
{
	public abstract decimal Apply(decimal gross);

	public abstract string Describe();
}
