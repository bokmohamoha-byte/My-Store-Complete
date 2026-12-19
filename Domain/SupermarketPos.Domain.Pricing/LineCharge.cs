namespace SupermarketPos.Domain.Pricing;

public sealed record LineCharge(CartLine Line, decimal FinalGross);
