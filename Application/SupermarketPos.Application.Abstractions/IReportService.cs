using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SupermarketPos.Application.Dtos;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Application.Abstractions;

public interface IReportService
{
	Task<SalesReport> GetXReportAsync(DateTime day, CancellationToken ct = default(CancellationToken));

	Task<SalesReport> GetZReportAsync(DateTime day, CancellationToken ct = default(CancellationToken));

	Task<SalesReport> GetRangeReportAsync(DateTime fromInclusive, DateTime toExclusive, string title, CancellationToken ct = default(CancellationToken));

	Task<IReadOnlyList<Sale>> GetSalesAsync(DateTime fromInclusive, DateTime toExclusive, CancellationToken ct = default(CancellationToken));
}
