using System;
using System.Threading;
using System.Threading.Tasks;

namespace SupermarketPos.Application.Abstractions;

public interface IUnitOfWork
{
	Task SaveChangesAsync(CancellationToken ct = default(CancellationToken));

	Task<T> ExecuteInTransactionAsync<T>(Func<CancellationToken, Task<T>> work, CancellationToken ct = default(CancellationToken));
}
