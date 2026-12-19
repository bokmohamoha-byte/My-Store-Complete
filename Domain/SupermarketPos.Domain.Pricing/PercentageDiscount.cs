using SupermarketPos.Domain.Common;

namespace SupermarketPos.Domain.Pricing;

public sealed class PercentageDiscount : Discount
{
	public decimal Rate { get; }

	public PercentageDiscount(decimal rate)
	{
		if (rate < 0m || rate > 1m)
		{
			throw new DomainException("Percentage discount rate must be between 0 and 1.");
		}
		Rate = rate;
	}

	public override decimal Apply(decimal gross)
	{
		return Money.Round2(gross * (1m - Rate));
	}

	public override string Describe()
	{
		return $"-%{Rate * 100m:0.#}";
	}
}
