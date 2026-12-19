namespace SupermarketPos.Application.Dtos;

public sealed record PaymentSplit(int CashCount, decimal CashTotal, int CardCount, decimal CardTotal)
{
	public int TotalCount => CashCount + CardCount;

	public decimal TotalAmount => CashTotal + CardTotal;
}
