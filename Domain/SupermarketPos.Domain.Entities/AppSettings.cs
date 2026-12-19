using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SupermarketPos.Domain.Common;

namespace SupermarketPos.Domain.Entities;

public sealed class AppSettings
{
	public int Id { get; private set; } = 1;

	public string StoreName { get; private set; } = "سوبرماركت";

	public string StoreAddress { get; private set; } = string.Empty;

	public string Language { get; private set; } = "ar";

	public decimal LowStockThreshold { get; private set; } = 5m;

	public string VatRatesCsv { get; private set; } = "0";

	public IReadOnlyList<decimal> VatRates => VatRatesCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(decimal.Parse).ToList();

	private AppSettings()
	{
	}

	public AppSettings(string storeName, string storeAddress, string language, decimal lowStockThreshold, IEnumerable<decimal> vatRates)
	{
		Update(storeName, storeAddress, language, lowStockThreshold, vatRates);
	}

	public void Update(string storeName, string storeAddress, string language, decimal lowStockThreshold, IEnumerable<decimal> vatRates)
	{
		if (string.IsNullOrWhiteSpace(storeName))
		{
			throw new DomainException("Store name cannot be empty.");
		}
		if (lowStockThreshold < 0m)
		{
			throw new DomainException("Low-stock threshold cannot be negative.");
		}
		List<decimal> list = vatRates?.ToList() ?? new List<decimal>();
		if (list.Count == 0)
		{
			throw new DomainException("At least one VAT rate is required.");
		}
		if (list.Any((decimal r) => r < 0m || r > 1m))
		{
			throw new DomainException("VAT rates must be between 0 and 1.");
		}
		StoreName = storeName.Trim();
		StoreAddress = storeAddress?.Trim() ?? string.Empty;
		Language = (string.IsNullOrWhiteSpace(language) ? "ar" : language.Trim().ToLowerInvariant());
		LowStockThreshold = lowStockThreshold;
		VatRatesCsv = string.Join(',', list.Select((decimal r) => r.ToString(CultureInfo.InvariantCulture)));
	}
}
