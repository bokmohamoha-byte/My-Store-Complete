namespace SupermarketPos.Domain.Common;

public sealed class InsufficientStockException : DomainException
{
	public string ProductName { get; }

	public decimal Available { get; }

	public decimal Requested { get; }

	public InsufficientStockException(string productName, decimal available, decimal requested)
		: base($"Insufficient stock for '{productName}': available {available}, requested {requested}.")
	{
		ProductName = productName;
		Available = available;
		Requested = requested;
	}
}
