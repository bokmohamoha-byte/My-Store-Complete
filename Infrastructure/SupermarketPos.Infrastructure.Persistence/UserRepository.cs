using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Infrastructure.Persistence;

public sealed class UserRepository : IUserRepository
{
	private readonly PosDbContext _db;

	public UserRepository(PosDbContext db)
	{
		_db = db;
	}

	public Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default(CancellationToken))
	{
		return _db.Users.FirstOrDefaultAsync((User u) => u.Username == username, ct);
	}

	public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken ct = default(CancellationToken))
	{
		return await _db.Users.OrderBy((User u) => u.Username).ToListAsync(ct);
	}

	public async Task AddAsync(User user, CancellationToken ct = default(CancellationToken))
	{
		await _db.Users.AddAsync(user, ct);
	}
}
