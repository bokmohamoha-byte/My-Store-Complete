using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Domain.Common;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Infrastructure.Persistence;

public static class DatabaseSeeder
{
	public static async Task SeedAsync(PosDbContext db, IPasswordHasher hasher, CancellationToken ct = default(CancellationToken))
	{
		AppSettings appSettings = await db.Settings.FirstOrDefaultAsync(ct);
		if (appSettings == null)
		{
			db.Settings.Add(new AppSettings("سوبرماركت الجزائر", "الجزائر العاصمة", "ar", 5m, new decimal[3]));
		}
		else
		{
			appSettings.Update(appSettings.StoreName.Contains("Süpermarket", StringComparison.OrdinalIgnoreCase) ? "سوبرماركت الجزائر" : appSettings.StoreName, appSettings.StoreAddress.Contains("İstanbul", StringComparison.OrdinalIgnoreCase) ? "الجزائر العاصمة" : appSettings.StoreAddress, (appSettings.Language == "tr") ? "ar" : appSettings.Language, appSettings.LowStockThreshold, new decimal[1]);
		}
		User user = await db.Users.FirstOrDefaultAsync((User u) => u.Username == "admin", ct);
		if (user == null)
		{
			db.Users.Add(new User("admin", hasher.Hash("youcef18"), "مدير", UserRole.Admin));
		}
		else if (hasher.Verify("admin", user.PasswordHash) || hasher.Verify("1234", user.PasswordHash))
		{
			user.SetPasswordHash(hasher.Hash("youcef18"));
		}
		if (user?.DisplayName == "Yönetici")
		{
			user.SetDisplayName("مدير");
		}
		User user2 = await db.Users.FirstOrDefaultAsync((User u) => u.Username == "kasa", ct);
		if (user2?.DisplayName == "Kasiyer")
		{
			user2.SetDisplayName("كاشير");
		}
		await MigrateLegacyCatalogAsync(db, ct);
		await RemoveSeedProductsAsync(db, ct);
		if (!(await db.Categories.AnyAsync(ct)))
		{
			db.Categories.AddRange(new Category("مشروبات"), new Category("منتجات الألبان"), new Category("مأكولات خفيفة"), new Category("خضر وفواكه"), new Category("مخبوزات"), new Category("مواد التنظيف"), new Category("مأكولات الفطور"), new Category("عجائن وبقوليات"), new Category("مجمدات"), new Category("العناية الشخصية"), new Category("لحوم ودواجن"));
		}
		await db.SaveChangesAsync(ct);
	}

	private static async Task RemoveSeedProductsAsync(PosDbContext db, CancellationToken ct)
	{
		HashSet<string> knownBarcodes = new HashSet<string>(StringComparer.Ordinal);
		string[] array = new string[2] { "869", "611" };
		foreach (string text in array)
		{
			for (int j = 1; j <= 70; j++)
			{
				knownBarcodes.Add(Ean13(text + j.ToString("D9")));
			}
		}
		Dictionary<string, (string[] Names, decimal[] Prices)> weighedExamples = new Dictionary<string, (string[], decimal[])>(StringComparer.Ordinal)
		{
			["00001"] = (new string[1] { "طماطم" }, new decimal[2] { 21.90m, 180m }),
			["00002"] = (new string[1] { "تفاح" }, new decimal[2] { 18.50m, 220m }),
			["00003"] = (new string[1] { "موز" }, new decimal[2] { 39.90m, 280m }),
			["00004"] = (new string[1] { "خيار" }, new decimal[2] { 16.90m, 170m }),
			["00005"] = (new string[1] { "بطاطا" }, new decimal[2] { 14.90m, 130m }),
			["00006"] = (new string[1] { "بصل" }, new decimal[2] { 12.90m, 120m }),
			["00007"] = (new string[1] { "برتقال" }, new decimal[2] { 22.90m, 210m }),
			["00008"] = (new string[1] { "فلفل أخضر" }, new decimal[2] { 34.90m, 320m }),
			["00010"] = (new string[2] { "لحم بقري مفروم", "لحم بقري" }, new decimal[2] { 289m, 2100m }),
			["00011"] = (new string[1] { "صدر دجاج" }, new decimal[2] { 149m, 680m }),
			["00012"] = (new string[2] { "ريش خروف", "لحم خروف" }, new decimal[2] { 459m, 2600m })
		};
		List<Product> entities = (await db.Products.ToListAsync(ct)).Where(delegate(Product product)
		{
			if (knownBarcodes.Contains(product.Barcode))
			{
				return true;
			}
			string text2 = weighedExamples.Keys.FirstOrDefault((string code) => product.Barcode == Ean13("20" + code + "00000"));
			return text2 != null && weighedExamples[text2].Names.Contains<string>(product.Name, StringComparer.Ordinal) && weighedExamples[text2].Prices.Contains(product.UnitPrice);
		}).ToList();
		db.Products.RemoveRange(entities);
	}

	private static async Task MigrateLegacyCatalogAsync(PosDbContext db, CancellationToken ct)
	{
		Dictionary<string, string> categoryNames = new Dictionary<string, string>(StringComparer.Ordinal)
		{
			["İçecekler"] = "مشروبات",
			["Süt Ürünleri"] = "منتجات الألبان",
			["Atıştırmalık"] = "مأكولات خفيفة",
			["Manav"] = "خضر وفواكه",
			["Fırın"] = "مخبوزات",
			["Temizlik"] = "مواد التنظيف",
			["Kahvaltılık"] = "مأكولات الفطور",
			["Bakliyat & Makarna"] = "عجائن وبقوليات",
			["Dondurulmuş"] = "مجمدات",
			["Kişisel Bakım"] = "العناية الشخصية",
			["Kasap"] = "لحوم ودواجن"
		};
		foreach (Category item in await db.Categories.ToListAsync(ct))
		{
			if (categoryNames.TryGetValue(item.Name, out string value))
			{
				item.Rename(value);
			}
		}
		Dictionary<string, string> productNames = new Dictionary<string, string>(StringComparer.Ordinal)
		{
			["Su 0.5L"] = "ماء معدني 0.5 لتر",
			["Su 5L"] = "ماء معدني 5 لتر",
			["Kola 1L"] = "مشروب غازي 1 لتر",
			["Kola 330ml"] = "مشروب غازي 330 مل",
			["Portakal Suyu 1L"] = "عصير برتقال 1 لتر",
			["Ayran 300ml"] = "لبن 300 مل",
			["Maden Suyu 200ml"] = "ماء معدني غازي 200 مل",
			["Türk Kahvesi 100g"] = "قهوة 100 غ",
			["Çay 1kg"] = "شاي 1 كغ",
			["Enerji İçeceği 250ml"] = "مشروب طاقة 250 مل",
			["Süt 1L"] = "حليب 1 لتر",
			["Yoğurt 1kg"] = "ياغورت 1 كغ",
			["Beyaz Peynir 500g"] = "جبن أبيض 500 غ",
			["Kaşar Peyniri 400g"] = "جبن 400 غ",
			["Tereyağı 250g"] = "زبدة 250 غ",
			["Yumurta 10'lu"] = "بيض 10 حبات",
			["Krema 200ml"] = "كريمة 200 مل",
			["Çikolata 80g"] = "شوكولاطة 80 غ",
			["Cips 150g"] = "رقائق بطاطا 150 غ",
			["Bisküvi 200g"] = "بسكويت 200 غ",
			["Kraker 100g"] = "مقرمشات 100 غ",
			["Karışık Kuruyemiş 250g"] = "مكسرات مشكلة 250 غ",
			["Gofret 40g"] = "ويفر 40 غ",
			["Ekmek"] = "خبز",
			["Tam Buğday Ekmek"] = "خبز قمح كامل",
			["Simit"] = "خبز سمسم",
			["Poğaça"] = "فطيرة",
			["Kek 250g"] = "كعكة 250 غ",
			["Bulaşık Deterjanı 1L"] = "سائل غسل الأواني 1 لتر",
			["Çamaşır Deterjanı 2L"] = "مسحوق غسيل 2 لتر",
			["Yüzey Temizleyici 750ml"] = "منظف أسطح 750 مل",
			["Çöp Poşeti 10'lu"] = "أكياس نفايات 10 قطع",
			["Bulaşık Süngeri 3'lü"] = "إسفنج غسل الأواني 3 قطع",
			["Bal 450g"] = "عسل 450 غ",
			["Vişne Reçeli 380g"] = "مربى كرز 380 غ",
			["Siyah Zeytin 500g"] = "زيتون أسود 500 غ",
			["Tahin 300g"] = "طحينة 300 غ",
			["Mısır Gevreği 300g"] = "رقائق ذرة 300 غ",
			["Pirinç 1kg"] = "أرز 1 كغ",
			["Makarna 500g"] = "معكرونة 500 غ",
			["Kırmızı Mercimek 1kg"] = "عدس أحمر 1 كغ",
			["Nohut 1kg"] = "حمص 1 كغ",
			["Un 1kg"] = "دقيق 1 كغ",
			["Toz Şeker 1kg"] = "سكر 1 كغ",
			["Ayçiçek Yağı 1L"] = "زيت دوار الشمس 1 لتر",
			["Domates Salçası 700g"] = "معجون طماطم 700 غ",
			["Dondurma 1L"] = "آيس كريم 1 لتر",
			["Donuk Pizza"] = "بيتزا مجمدة",
			["Donuk Patates 1kg"] = "بطاطا مجمدة 1 كغ",
			["Donuk Karışık Sebze 1kg"] = "خضر مشكلة مجمدة 1 كغ",
			["Şampuan 400ml"] = "شامبو 400 مل",
			["Diş Macunu 100ml"] = "معجون أسنان 100 مل",
			["Sabun 4'lü"] = "صابون 4 قطع",
			["Tuvalet Kağıdı 16'lı"] = "ورق مرحاض 16 لفة",
			["Kağıt Havlu 6'lı"] = "مناشف ورقية 6 قطع",
			["Domates"] = "طماطم",
			["Elma"] = "تفاح",
			["Muz"] = "موز",
			["Salatalık"] = "خيار",
			["Patates"] = "بطاطا",
			["Soğan"] = "بصل",
			["Portakal"] = "برتقال",
			["Yeşil Biber"] = "فلفل أخضر",
			["Dana Kıyma"] = "لحم بقري مفروم",
			["Tavuk Göğsü"] = "صدر دجاج",
			["Kuzu Pirzola"] = "ريش خروف"
		};
		foreach (Product item2 in await db.Products.ToListAsync(ct))
		{
			if (productNames.TryGetValue(item2.Name, out string value2))
			{
				item2.SetName(value2);
			}
			if (item2.VatRate != 0m)
			{
				item2.SetVatRate(0m);
			}
		}
	}

	private static string Ean13(string base12)
	{
		int num = 0;
		for (int i = 0; i < 12; i++)
		{
			int num2 = base12[i] - 48;
			num += ((i % 2 == 0) ? num2 : (num2 * 3));
		}
		return base12 + (10 - num % 10) % 10;
	}
}
