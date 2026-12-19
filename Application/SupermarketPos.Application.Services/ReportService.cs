using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Application.Dtos;
using SupermarketPos.Domain.Common;
using SupermarketPos.Domain.Entities;
using SupermarketPos.Domain.Pricing;

namespace SupermarketPos.Application.Services;

public sealed class ReportService : IReportService
{
	private readonly ISaleRepository _sales;

	public ReportService(ISaleRepository sales)
	{
		_sales = sales;
	}

	public Task<SalesReport> GetXReportAsync(DateTime day, CancellationToken ct = default(CancellationToken))
	{
		return BuildAsync("X-Report", day.Date, day.Date.AddDays(1.0), ct);
	}

	public Task<SalesReport> GetZReportAsync(DateTime day, CancellationToken ct = default(CancellationToken))
	{
		return BuildAsync("Z-Report", day.Date, day.Date.AddDays(1.0), ct);
	}

	public Task<SalesReport> GetRangeReportAsync(DateTime fromInclusive, DateTime toExclusive, string title, CancellationToken ct = default(CancellationToken))
	{
		return BuildAsync(title, fromInclusive, toExclusive, ct);
	}

	public Task<IReadOnlyList<Sale>> GetSalesAsync(DateTime fromInclusive, DateTime toExclusive, CancellationToken ct = default(CancellationToken))
	{
		return _sales.GetByDateRangeAsync(fromInclusive, toExclusive, ct);
	}

	private async Task<SalesReport> BuildAsync(string title, DateTime from, DateTime to, CancellationToken ct)
	{
		IReadOnlyList<Sale> readOnlyList = await _sales.GetByDateRangeAsync(from, to, ct);
		decimal grossTotal = Money.Round2(readOnlyList.Sum((Sale s) => s.GrossTotal));
		decimal netTotal = Money.Round2(readOnlyList.Sum((Sale s) => s.NetTotal));
		decimal vatTotal = Money.Round2(readOnlyList.Sum((Sale s) => s.VatTotal));
		IReadOnlyList<VatGroup> vatBreakdown = PricingService.ExtractGroups(from l in readOnlyList.SelectMany((Sale s) => s.Lines)
			select (VatRate: l.VatRate, LineGross: l.LineGross));
		List<Sale> list = readOnlyList.Where((Sale s) => s.PaymentMethod == "CASH").ToList();
		List<Sale> list2 = readOnlyList.Where((Sale s) => s.PaymentMethod == "CARD").ToList();
		PaymentSplit paymentSplit = new PaymentSplit(list.Count, Money.Round2(list.Sum((Sale s) => s.AmountPaid)), list2.Count, Money.Round2(list2.Sum((Sale s) => s.AmountPaid)));
		return new SalesReport(title, from, to, readOnlyList.Count, grossTotal, netTotal, vatTotal, vatBreakdown, paymentSplit);
	}
}
