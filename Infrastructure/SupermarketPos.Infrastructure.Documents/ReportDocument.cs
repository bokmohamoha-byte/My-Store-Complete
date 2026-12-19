using System;
using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SupermarketPos.Application.Dtos;

namespace SupermarketPos.Infrastructure.Documents;

public sealed class ReportDocument : IDocument
{
	private readonly SalesReport _report;

	private readonly string _storeName;

	private readonly CultureInfo _culture;

	private readonly string _language;

	public ReportDocument(SalesReport report, string storeName, string language)
	{
		_report = report;
		_storeName = storeName;
		_language = language;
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
			page.Size(PageSizes.A4);
			page.Margin(30f);
			page.DefaultTextStyle((TextStyle t) => t.FontSize(10f));
			page.Header().Column(delegate(ColumnDescriptor col)
			{
				col.Item().Text(_storeName).Bold()
					.FontSize(16f);
				col.Item().Text(_report.Title).FontSize(13f)
					.Bold();
				col.Item().Text($"{_report.FromInclusive:dd.MM.yyyy} – {_report.ToExclusive.AddSeconds(-1.0):dd.MM.yyyy}").FontSize(9f);
				col.Item().PaddingTop(6f).LineHorizontal(1f);
			});
			page.Content().PaddingVertical(10f).Column(delegate(ColumnDescriptor col)
			{
				col.Spacing(4f);
				col.Item().Text($"{L("sale_count")}: {_report.SaleCount}");
				col.Item().Row(delegate(RowDescriptor r)
				{
					r.RelativeItem().Text(L("gross_total")).Bold();
					r.ConstantItem(120f).AlignRight().Text(Price(_report.GrossTotal))
						.Bold();
				});
				col.Item().PaddingTop(10f).Text(L("payment_split"))
					.Bold()
					.FontSize(12f);
				col.Item().Row(delegate(RowDescriptor r)
				{
					r.RelativeItem().Text($"{L("cash")} ({_report.PaymentSplit.CashCount} {L("sales")})");
					r.ConstantItem(120f).AlignRight().Text(Price(_report.PaymentSplit.CashTotal));
				});
				col.Item().Row(delegate(RowDescriptor r)
				{
					r.RelativeItem().Text(L("total")).Bold();
					r.ConstantItem(120f).AlignRight().Text(Price(_report.PaymentSplit.CashTotal))
						.Bold();
				});
			});
			page.Footer().AlignRight().Text(delegate(TextDescriptor t)
			{
				t.Span(L("generated")).FontSize(8f);
				t.Span(DateTime.Now.ToString("dd.MM.yyyy HH:mm", _culture)).FontSize(8f);
			});
		});
	}

	private string Price(decimal value)
	{
		return value.ToString("N2", _culture) + " دج";
	}

	private string L(string key)
	{
		string language = _language;
		if (!(language == "fr"))
		{
			if (language == "en")
			{
				return key switch
				{
					"sale_count" => "Sale count", 
					"gross_total" => "Gross total", 
					"payment_split" => "Payments", 
					"cash" => "Cash", 
					"sales" => "sales", 
					"total" => "Total", 
					"generated" => "Generated: ", 
					_ => key, 
				};
			}
			return key switch
			{
				"sale_count" => "عدد المبيعات", 
				"gross_total" => "الإجمالي الإجمالي", 
				"payment_split" => "تفاصيل الدفع", 
				"cash" => "نقدا", 
				"sales" => "مبيعات", 
				"total" => "الإجمالي", 
				"generated" => "تاريخ الإنشاء: ", 
				_ => key, 
			};
		}
		return key switch
		{
			"sale_count" => "Nombre de ventes", 
			"gross_total" => "Total brut", 
			"payment_split" => "Paiements", 
			"cash" => "Espèces", 
			"sales" => "ventes", 
			"total" => "Total", 
			"generated" => "Généré le : ", 
			_ => key, 
		};
	}
}
