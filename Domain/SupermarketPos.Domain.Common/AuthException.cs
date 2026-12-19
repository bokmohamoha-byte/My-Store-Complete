namespace SupermarketPos.Domain.Common;

public sealed class AuthException : DomainException
{
	public AuthException(string message)
		: base(message)
	{
	}
}
