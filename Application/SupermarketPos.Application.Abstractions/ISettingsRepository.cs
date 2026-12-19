using System.Threading;
using System.Threading.Tasks;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Application.Abstractions;

public interface ISettingsRepository
{
	Task<AppSettings> GetAsync(CancellationToken ct = default(CancellationToken));

	Task SaveAsync(AppSettings settings, CancellationToken ct = default(CancellationToken));
}
