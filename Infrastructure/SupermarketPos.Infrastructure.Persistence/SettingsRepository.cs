using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Infrastructure.Persistence;

public sealed class SettingsRepository : ISettingsRepository
{
	private readonly PosDbContext _db;

	public SettingsRepository(PosDbContext db)
	{
		_db = db;
	}

	public async Task<AppSettings> GetAsync(CancellationToken ct = default(CancellationToken))
	{
		AppSettings settings = await _db.Settings.FirstOrDefaultAsync(ct);
		if (settings == null)
		{
			settings = new AppSettings("سوبرماركت", string.Empty, "ar", 5m, new decimal[1]);
			await _db.Settings.AddAsync(settings, ct);
			await _db.SaveChangesAsync(ct);
		}
		return settings;
	}

	public async Task SaveAsync(AppSettings settings, CancellationToken ct = default(CancellationToken))
	{
		if (settings.Id == 0)
		{
			await _db.Settings.AddAsync(settings, ct);
		}
		else
		{
			_db.Settings.Update(settings);
		}
		await _db.SaveChangesAsync(ct);
	}
}
