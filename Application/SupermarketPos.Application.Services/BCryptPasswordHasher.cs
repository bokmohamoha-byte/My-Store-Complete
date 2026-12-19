using BCrypt.Net;
using SupermarketPos.Application.Abstractions;

namespace SupermarketPos.Application.Services;

public sealed class BCryptPasswordHasher : IPasswordHasher
{
	public string Hash(string password)
	{
		return BCrypt.Net.BCrypt.HashPassword(password);
	}

	public bool Verify(string password, string hash)
	{
		try
		{
			return BCrypt.Net.BCrypt.Verify(password, hash);
		}
		catch
		{
			return false;
		}
	}
}
