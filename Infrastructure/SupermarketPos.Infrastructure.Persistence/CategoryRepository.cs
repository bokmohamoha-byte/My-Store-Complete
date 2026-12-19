using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Infrastructure.Persistence;

public sealed class CategoryRepository : ICategoryRepository
{
	private readonly PosDbContext _db;

	public CategoryRepository(PosDbContext db)
	{
		_db = db;
	}

	public async Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken ct = default(CancellationToken))
	{
		return await _db.Categories.OrderBy((Category c) => c.Name).ToListAsync(ct);
	}

	public Task<Category?> GetByIdAsync(int id, CancellationToken ct = default(CancellationToken))
	{
		return _db.Categories.FirstOrDefaultAsync((Category c) => c.Id == id, ct);
	}

	public async Task AddAsync(Category category, CancellationToken ct = default(CancellationToken))
	{
		await _db.Categories.AddAsync(category, ct);
	}

	public void Remove(Category category)
	{
		_db.Categories.Remove(category);
	}
}
