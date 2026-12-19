using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using QuestPDF;
using QuestPDF.Infrastructure;
using SupermarketPos.Application.Abstractions;
using SupermarketPos.Application.Services;
using SupermarketPos.Infrastructure.Documents;
using SupermarketPos.Infrastructure.Persistence;

namespace SupermarketPos.Infrastructure;

public static class DependencyInjection
{
	public static IServiceCollection AddPos(this IServiceCollection services, string? dbPath = null)
	{
		Settings.License = LicenseType.Community;
		if (dbPath == null)
		{
			dbPath = DefaultDbPath();
		}
		services.AddDbContext<PosDbContext>(delegate(DbContextOptionsBuilder options)
		{
			SqliteConnectionStringBuilder connection = new SqliteConnectionStringBuilder
			{
				DataSource = dbPath,
				DefaultTimeout = 30
			};
			options.UseSqlite(connection.ConnectionString)
				.AddInterceptors(new SqliteDurabilityInterceptor());
		});
		services.AddScoped<IProductRepository, ProductRepository>();
		services.AddScoped<ICategoryRepository, CategoryRepository>();
		services.AddScoped<ISaleRepository, SaleRepository>();
		services.AddScoped<IUserRepository, UserRepository>();
		services.AddScoped<ISettingsRepository, SettingsRepository>();
		services.AddScoped<IReceiptNumberGenerator, ReceiptNumberGenerator>();
		services.AddScoped<IUnitOfWork, UnitOfWork>();
		services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
		services.AddScoped<IAuthService, AuthService>();
		services.AddScoped<ISaleService, SaleService>();
		services.AddScoped<IInventoryService, InventoryService>();
		services.AddScoped<IReportService, ReportService>();
		services.AddScoped<IBarcodeService, BarcodeService>();
		services.AddScoped<IReceiptService, ReceiptService>();
		services.AddScoped<IReportPdfService, ReportPdfService>();
		services.AddScoped<IShelfLabelService, ShelfLabelService>();
		return services;
	}

	public static async Task InitializeDatabaseAsync(IServiceProvider provider, CancellationToken ct = default(CancellationToken))
	{
		PosDbContext db = provider.GetRequiredService<PosDbContext>();
		await db.Database.OpenConnectionAsync(ct);
		try
		{
			await db.Database.ExecuteSqlRawAsync("PRAGMA journal_mode=WAL;", ct);
			await db.Database.ExecuteSqlRawAsync("PRAGMA synchronous=FULL;", ct);
			await db.Database.ExecuteSqlRawAsync("PRAGMA busy_timeout=30000;", ct);
			await db.Database.MigrateAsync(ct);
			IPasswordHasher requiredService = provider.GetRequiredService<IPasswordHasher>();
			await DatabaseSeeder.SeedAsync(db, requiredService, ct);
		}
		finally
		{
			await db.Database.CloseConnectionAsync();
		}
	}

	public static string DefaultDbPath()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SupermarketPos");
		Directory.CreateDirectory(text);
		return Path.Combine(text, "pos.db");
	}
}
