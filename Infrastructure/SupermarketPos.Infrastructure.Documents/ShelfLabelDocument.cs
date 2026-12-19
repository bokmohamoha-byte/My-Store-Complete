using System.Collections.Generic;
using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SupermarketPos.Domain.Common;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Infrastructure.Documents;

public sealed class ShelfLabelDocument : IDocument
{
	private readonly IReadOnlyList<Product> _products;

	private readonly string _storeName;

	private readonly CultureInfo _culture;

	public ShelfLabelDocument(IReadOnlyList<Product> products, string storeName, string language)
	{
		_products = products;
		_storeName = storeName;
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
			page.Margin(20f);
			page.DefaultTextStyle((TextStyle t) => t.FontSize(9f));
			page.Content().Table(delegate(TableDescriptor table)
			{
				table.ColumnsDefinition(delegate(TableColumnsDefinitionDescriptor c)
				{
					c.RelativeColumn();
					c.RelativeColumn();
					c.RelativeColumn();
				});
				foreach (Product p in _products)
				{
					table.Cell().Padding(5f).Element(delegate(IContainer c)
					{
						Label(c, p);
					}, "c => Label(c, p)", "Compose", "/root/SupermarketPos/src/SupermarketPos.Infrastructure/Documents/ShelfLabelDocument.cs", 49);
				}
			});
		});
	}

	private void Label(IContainer container, Product product)
	{
		container.Border(1f).BorderColor("#CBD5E1").Padding(8f)
			.Column(delegate(ColumnDescriptor col)
			{
				col.Item().Text(_storeName).FontSize(7f)
					.FontColor("#64748B");
				col.Item().PaddingTop(2f).Text(product.Name)
					.Bold()
					.FontSize(12f);
				col.Item().Text(product.UnitPrice.ToString("N2", _culture) + " دج" + ((product.Unit == SupermarketPos.Domain.Common.Unit.Kilogram) ? " / kg" : "")).FontSize(15f)
					.Bold()
					.FontColor("#2563EB");
				byte[] array = BarcodeImage.TryRenderEan13(product.Barcode);
				if (array != null)
				{
					col.Item().PaddingTop(4f).AlignCenter()
						.Height(48f)
						.Image(array)
						.FitHeight();
				}
				else
				{
					col.Item().PaddingTop(4f).AlignCenter()
						.Text(product.Barcode)
						.FontSize(8f);
				}
			});
	}
}
