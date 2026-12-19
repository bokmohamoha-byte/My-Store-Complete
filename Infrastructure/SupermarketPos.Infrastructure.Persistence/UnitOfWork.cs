using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SupermarketPos.Application.Abstractions;

namespace SupermarketPos.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
	private readonly PosDbContext _db;

	public UnitOfWork(PosDbContext db)
	{
		_db = db;
	}

	public Task SaveChangesAsync(CancellationToken ct = default(CancellationToken))
	{
		return _db.SaveChangesAsync(ct);
	}

	public async Task<T> ExecuteInTransactionAsync<T>(Func<CancellationToken, Task<T>> work, CancellationToken ct = default(CancellationToken))
	{
		return await _db.Database.CreateExecutionStrategy().ExecuteAsync(async delegate
		{
			T result2;
			await using (IDbContextTransaction tx = await _db.Database.BeginTransactionAsync(ct))
			{
				try
				{
					T result = await work(ct);
					await tx.CommitAsync(ct);
					result2 = result;
				}
				catch
				{
					await tx.RollbackAsync(ct);
					throw;
				}
			}
			return result2;
		});
	}
}
