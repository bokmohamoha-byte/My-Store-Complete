namespace SupermarketPos.Domain.Pricing;

public sealed record VatGroup(decimal Rate, decimal Gross, decimal Net, decimal Vat);
