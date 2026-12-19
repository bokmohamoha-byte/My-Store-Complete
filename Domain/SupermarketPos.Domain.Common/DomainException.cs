using System;

namespace SupermarketPos.Domain.Common;

public class DomainException : Exception
{
	public DomainException(string message)
		: base(message)
	{
	}
}
