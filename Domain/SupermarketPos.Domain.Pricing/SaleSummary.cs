using System.Collections.Generic;

namespace SupermarketPos.Domain.Pricing;

public sealed record SaleSummary(IReadOnlyList<LineCharge> LineCharges, IReadOnlyList<VatGroup> VatBreakdown, decimal GrossBeforeCartDiscount, decimal GrossTotal, decimal NetTotal, decimal VatTotal);
