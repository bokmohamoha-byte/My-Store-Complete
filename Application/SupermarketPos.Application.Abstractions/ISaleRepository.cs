using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Application.Abstractions;

public interface ISaleRepository
{
	Task AddAsync(Sale sale, CancellationToken ct = default(CancellationToken));

	Task<Sale?> GetByIdAsync(int id, CancellationToken ct = default(CancellationToken));

	Task<Sale?> GetByReceiptNoAsync(string receiptNo, CancellationToken ct = default(CancellationToken));

	Task<IReadOnlyList<Sale>> GetByDateRangeAsync(DateTime fromInclusive, DateTime toExclusive, CancellationToken ct = default(CancellationToken));
}
