using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Application.Abstractions;

public interface ICategoryRepository
{
	Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken ct = default(CancellationToken));

	Task<Category?> GetByIdAsync(int id, CancellationToken ct = default(CancellationToken));

	Task AddAsync(Category category, CancellationToken ct = default(CancellationToken));

	void Remove(Category category);
}
