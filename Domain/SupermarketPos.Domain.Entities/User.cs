using SupermarketPos.Domain.Common;

namespace SupermarketPos.Domain.Entities;

public sealed class User
{
	public int Id { get; private set; }

	public string Username { get; private set; } = string.Empty;

	public string PasswordHash { get; private set; } = string.Empty;

	public string DisplayName { get; private set; } = string.Empty;

	public UserRole Role { get; private set; }

	public bool IsAdmin => Role == UserRole.Admin;

	private User()
	{
	}

	public User(string username, string passwordHash, string displayName, UserRole role)
	{
		if (string.IsNullOrWhiteSpace(username))
		{
			throw new DomainException("Username cannot be empty.");
		}
		if (string.IsNullOrWhiteSpace(passwordHash))
		{
			throw new DomainException("Password hash cannot be empty.");
		}
		Username = username.Trim();
		PasswordHash = passwordHash;
		DisplayName = (string.IsNullOrWhiteSpace(displayName) ? username.Trim() : displayName.Trim());
		Role = role;
	}

	public void SetDisplayName(string displayName)
	{
		if (string.IsNullOrWhiteSpace(displayName))
		{
			throw new DomainException("Display name cannot be empty.");
		}
		DisplayName = displayName.Trim();
	}

	public void SetPasswordHash(string passwordHash)
	{
		if (string.IsNullOrWhiteSpace(passwordHash))
		{
			throw new DomainException("Password hash cannot be empty.");
		}
		PasswordHash = passwordHash;
	}
}
