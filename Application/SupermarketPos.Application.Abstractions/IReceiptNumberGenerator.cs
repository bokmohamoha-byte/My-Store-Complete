using System;
using System.Threading;
using System.Threading.Tasks;

namespace SupermarketPos.Application.Abstractions;

public interface IReceiptNumberGenerator
{
	Task<string> NextAsync(DateTime now, CancellationToken ct = default(CancellationToken));
}
