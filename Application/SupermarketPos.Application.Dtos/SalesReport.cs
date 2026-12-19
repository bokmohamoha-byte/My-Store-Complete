using System;
using System.Collections.Generic;
using SupermarketPos.Domain.Pricing;

namespace SupermarketPos.Application.Dtos;

public sealed record SalesReport(string Title, DateTime FromInclusive, DateTime ToExclusive, int SaleCount, decimal GrossTotal, decimal NetTotal, decimal VatTotal, IReadOnlyList<VatGroup> VatBreakdown, PaymentSplit PaymentSplit);
