using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Application.Abstractions;

public interface IUserRepository
{
	Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default(CancellationToken));

	Task<IReadOnlyList<User>> GetAllAsync(CancellationToken ct = default(CancellationToken));

	Task AddAsync(User user, CancellationToken ct = default(CancellationToken));
}
