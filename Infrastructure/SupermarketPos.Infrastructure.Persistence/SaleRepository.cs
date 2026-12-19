using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Infrastructure.Persistence;

public sealed class SaleRepository : ISaleRepository
{
	private readonly PosDbContext _db;

	public SaleRepository(PosDbContext db)
	{
		_db = db;
	}

	public async Task AddAsync(Sale sale, CancellationToken ct = default(CancellationToken))
	{
		await _db.Sales.AddAsync(sale, ct);
	}

	public Task<Sale?> GetByIdAsync(int id, CancellationToken ct = default(CancellationToken))
	{
		return _db.Sales.Include((Sale s) => s.Lines).FirstOrDefaultAsync((Sale s) => s.Id == id, ct);
	}

	public Task<Sale?> GetByReceiptNoAsync(string receiptNo, CancellationToken ct = default(CancellationToken))
	{
		return _db.Sales.Include((Sale s) => s.Lines).FirstOrDefaultAsync((Sale s) => s.ReceiptNo == receiptNo, ct);
	}

	public async Task<IReadOnlyList<Sale>> GetByDateRangeAsync(DateTime fromInclusive, DateTime toExclusive, CancellationToken ct = default(CancellationToken))
	{
		return await (from s in _db.Sales.Include((Sale s) => s.Lines)
			where s.CreatedAt >= fromInclusive && s.CreatedAt < toExclusive
			orderby s.CreatedAt descending
			select s).ToListAsync(ct);
	}
}
