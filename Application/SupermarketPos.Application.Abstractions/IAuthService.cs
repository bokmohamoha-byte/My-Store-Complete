using System.Threading;
using System.Threading.Tasks;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Application.Abstractions;

public interface IAuthService
{
	User? CurrentUser { get; }

	bool IsLoggedIn { get; }

	Task<User> LoginAsync(string username, string password, CancellationToken ct = default(CancellationToken));

	void Logout();

	void RequireAdmin();
}
