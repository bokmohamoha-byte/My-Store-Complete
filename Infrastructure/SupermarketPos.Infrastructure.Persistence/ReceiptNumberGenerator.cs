using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Infrastructure.Persistence;

public sealed class ReceiptNumberGenerator : IReceiptNumberGenerator
{
	private readonly PosDbContext _db;

	public ReceiptNumberGenerator(PosDbContext db)
	{
		_db = db;
	}

	public async Task<string> NextAsync(DateTime now, CancellationToken ct = default(CancellationToken))
	{
		string prefix = $"{now.Year}-";
		string text = await (from s in _db.Sales
			where s.ReceiptNo.StartsWith(prefix)
			orderby s.ReceiptNo descending
			select s.ReceiptNo).FirstOrDefaultAsync(ct);
		int num = 1;
		if (text != null && int.TryParse(text.Substring(prefix.Length), out var result))
		{
			num = result + 1;
		}
		return prefix + num.ToString("D6");
	}
}
