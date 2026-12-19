using System.Collections.Generic;
using System.Linq;
using SupermarketPos.Domain.Common;

namespace SupermarketPos.Domain.Pricing;

public static class PricingService
{
	public static IReadOnlyList<VatGroup> VatBreakdown(IEnumerable<CartLine> lines)
	{
		return ExtractGroups(lines.Select((CartLine l) => (VatRate: l.VatRate, GrossTotal: l.GrossTotal)));
	}

	public static decimal GrossTotal(Cart cart)
	{
		decimal num = Money.Round2(cart.Lines.Sum((CartLine l) => l.GrossTotal));
		return cart.CartDiscount?.Apply(num) ?? num;
	}

	public static SaleSummary Summarize(Cart cart)
	{
		decimal num = Money.Round2(cart.Lines.Sum((CartLine l) => l.GrossTotal));
		decimal num2 = cart.CartDiscount?.Apply(num) ?? num;
		decimal factor = ((num == 0m) ? 1m : (num2 / num));
		List<LineCharge> list = cart.Lines.Select((CartLine l) => new LineCharge(l, Money.Round2(l.GrossTotal * factor))).ToList();
		if (list.Count > 0)
		{
			decimal num3 = num2 - list.Sum((LineCharge c) => c.FinalGross);
			if (num3 != 0m)
			{
				int index = list.IndexOf(list.OrderByDescending((LineCharge c) => c.FinalGross).First());
				list[index] = list[index]with
				{
					FinalGross = Money.Round2(list[index].FinalGross + num3)
				};
			}
		}
		IReadOnlyList<VatGroup> readOnlyList = ExtractGroups(list.Select((LineCharge c) => (VatRate: c.Line.VatRate, FinalGross: c.FinalGross)));
		decimal netTotal = Money.Round2(readOnlyList.Sum((VatGroup g) => g.Net));
		decimal vatTotal = Money.Round2(readOnlyList.Sum((VatGroup g) => g.Vat));
		return new SaleSummary(list, readOnlyList, num, num2, netTotal, vatTotal);
	}

	public static IReadOnlyList<VatGroup> ExtractGroups(IEnumerable<(decimal Rate, decimal Gross)> items)
	{
		return (from v in (from x in items
				group x by x.Rate).Select(delegate(IGrouping<decimal, (decimal Rate, decimal Gross)> g)
			{
				decimal num = Money.Round2(g.Sum(((decimal Rate, decimal Gross) x) => x.Gross));
				decimal num2 = Money.Round2(num / (1m + g.Key));
				decimal vat = Money.Round2(num - num2);
				return new VatGroup(g.Key, num, num2, vat);
			})
			orderby v.Rate
			select v).ToList();
	}
}
