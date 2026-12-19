using System;
using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Infrastructure.Documents;

public sealed class ReceiptDocument : IDocument
{
	private readonly Sale _sale;

	private readonly AppSettings _settings;

	private readonly CultureInfo _culture;

	public ReceiptDocument(Sale sale, AppSettings settings)
	{
		_sale = sale;
		_settings = settings;
		string language = settings.Language;
		_culture = ((language == "fr") ? CultureInfo.GetCultureInfo("fr-DZ") : ((!(language == "en")) ? CultureInfo.GetCultureInfo("ar-DZ") : CultureInfo.GetCultureInfo("en-DZ")));
	}

	public DocumentMetadata GetMetadata()
	{
		return DocumentMetadata.Default;
	}

	public void Compose(IDocumentContainer container)
	{
		container.Page(delegate(PageDescriptor page)
		{
			page.ContinuousSize(80f, Unit.Millimetre);
			page.Margin(6f);
			page.DefaultTextStyle((TextStyle t) => t.FontSize(8f).FontFamily("Consolas"));
			page.Content().Column(delegate(ColumnDescriptor col)
			{
				col.Item().AlignCenter().Text(_settings.StoreName)
					.Bold()
					.FontSize(11f);
				if (!string.IsNullOrWhiteSpace(_settings.StoreAddress))
				{
					col.Item().AlignCenter().Text(_settings.StoreAddress)
						.FontSize(7f);
				}
				col.Item().PaddingVertical(3f).LineHorizontal(0.5f);
				col.Item().Text(L("receipt_no") + " : " + _sale.ReceiptNo);
				col.Item().Text(L("date") + " : " + _sale.CreatedAt.ToString("dd.MM.yyyy HH:mm", _culture));
				col.Item().Text(L("cashier") + ": " + _sale.CashierName);
				col.Item().PaddingVertical(3f).LineHorizontal(0.5f);
				foreach (SaleLine line in _sale.Lines)
				{
					col.Item().Text(line.Name).Bold();
					col.Item().Row(delegate(RowDescriptor r)
					{
						r.RelativeItem().Text("  " + Qty(line) + " x " + Price(line.UnitPrice)).FontSize(7f);
						r.ConstantItem(60f).AlignRight().Text(Price(line.LineGross));
					});
					if (!string.IsNullOrWhiteSpace(line.DiscountDescription))
					{
						col.Item().Text("  " + L("discount") + " " + line.DiscountDescription).FontSize(7f)
							.Italic();
					}
				}
				col.Item().PaddingVertical(3f).LineHorizontal(0.5f);
				col.Item().Row(delegate(RowDescriptor r)
				{
					r.RelativeItem().Text(L("total").ToUpperInvariant()).Bold()
						.FontSize(11f);
					r.ConstantItem(80f).AlignRight().Text(Price(_sale.GrossTotal))
						.Bold()
						.FontSize(11f);
				});
				col.Item().PaddingVertical(3f).LineHorizontal(0.5f);
				col.Item().Row(delegate(RowDescriptor r)
				{
					r.RelativeItem().Text((_sale.PaymentMethod == "CASH") ? L("cash") : L("card"));
					r.ConstantItem(60f).AlignRight().Text(Price(_sale.AmountPaid));
				});
				decimal? cashTendered = _sale.CashTendered;
				if (cashTendered.HasValue)
				{
					decimal tendered = cashTendered.GetValueOrDefault();
					col.Item().Row(delegate(RowDescriptor r)
					{
						r.RelativeItem().Text(L("tendered"));
						r.ConstantItem(60f).AlignRight().Text(Price(tendered));
					});
					col.Item().Row(delegate(RowDescriptor r)
					{
						r.RelativeItem().Text(L("change")).Bold();
						r.ConstantItem(60f).AlignRight().Text(Price(_sale.ChangeGiven.GetValueOrDefault()))
							.Bold();
					});
				}
				col.Item().PaddingTop(6f).AlignCenter()
					.Text(L("thanks"))
					.FontSize(7f)
					.Italic();
			});
		});
	}

	private string Qty(SaleLine l)
	{
		if (!(l.Quantity == Math.Truncate(l.Quantity)))
		{
			return l.Quantity.ToString("0.000", _culture);
		}
		return l.Quantity.ToString("0", _culture);
	}

	private string Price(decimal value)
	{
		return value.ToString("N2", _culture) + " دج";
	}

	private string L(string key)
	{
		string language = _settings.Language;
		if (!(language == "fr"))
		{
			if (language == "en")
			{
				return key switch
				{
					"receipt_no" => "Receipt No", 
					"date" => "Date", 
					"cashier" => "Cashier", 
					"discount" => "Discount", 
					"total" => "TOTAL", 
					"cash" => "Cash", 
					"card" => "Card", 
					"tendered" => "Amount Tendered", 
					"change" => "Change", 
					"thanks" => "Thank you for shopping with us!", 
					_ => key, 
				};
			}
			return key switch
			{
				"receipt_no" => "رقم الإيصال", 
				"date" => "التاريخ", 
				"cashier" => "الكاشير", 
				"discount" => "خصم", 
				"total" => "الإجمالي", 
				"cash" => "نقدا", 
				"card" => "بطاقة", 
				"tendered" => "المبلغ المستلم", 
				"change" => "الباقي", 
				"thanks" => "شكرا لتسوقكم معنا!", 
				_ => key, 
			};
		}
		return key switch
		{
			"receipt_no" => "Reçu n°", 
			"date" => "Date", 
			"cashier" => "Caissier", 
			"discount" => "Remise", 
			"total" => "TOTAL", 
			"cash" => "Espèces", 
			"card" => "Carte", 
			"tendered" => "Montant reçu", 
			"change" => "Monnaie", 
			"thanks" => "Merci pour votre visite!", 
			_ => key, 
		};
	}
}
