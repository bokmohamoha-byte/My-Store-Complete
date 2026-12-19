using System;
using System.Collections.Generic;
using System.Linq;
using SupermarketPos.Domain.Common;
using SupermarketPos.Domain.Pricing;

namespace SupermarketPos.Domain.Entities;

public sealed class Sale
{
	private readonly List<SaleLine> _lines = new List<SaleLine>();

	public int Id { get; private set; }

	public Guid? ClientSaleId { get; private set; }

	public string ReceiptNo { get; private set; } = string.Empty;

	public DateTime CreatedAt { get; private set; }

	public int CashierId { get; private set; }

	public string CashierName { get; private set; } = string.Empty;

	public IReadOnlyList<SaleLine> Lines => _lines;

	public decimal GrossTotal { get; private set; }

	public decimal NetTotal { get; private set; }

	public decimal VatTotal { get; private set; }

	public string PaymentMethod { get; private set; } = string.Empty;

	public decimal AmountPaid { get; private set; }

	public decimal? CashTendered { get; private set; }

	public decimal? ChangeGiven { get; private set; }

	public IReadOnlyList<VatGroup> VatBreakdown => PricingService.ExtractGroups(_lines.Select((SaleLine l) => (VatRate: l.VatRate, LineGross: l.LineGross)));

	private Sale()
	{
	}

	public Sale(string receiptNo, int cashierId, string cashierName, IEnumerable<SaleLine> lines, decimal grossTotal, decimal netTotal, decimal vatTotal, Payment payment, DateTime createdAt, Guid? clientSaleId = null)
	{
		if (string.IsNullOrWhiteSpace(receiptNo))
		{
			throw new DomainException("Receipt number is required.");
		}
		ReceiptNo = receiptNo;
		ClientSaleId = clientSaleId;
		CashierId = cashierId;
		CashierName = cashierName;
		_lines.AddRange(lines);
		if (_lines.Count == 0)
		{
			throw new DomainException("A sale must have at least one line.");
		}
		GrossTotal = Money.Round2(grossTotal);
		NetTotal = Money.Round2(netTotal);
		VatTotal = Money.Round2(vatTotal);
		CreatedAt = createdAt;
		PaymentMethod = payment.Method;
		AmountPaid = payment.Amount;
		if (payment is CashPayment cashPayment)
		{
			CashTendered = cashPayment.Tendered;
			ChangeGiven = cashPayment.Change;
		}
	}
}
