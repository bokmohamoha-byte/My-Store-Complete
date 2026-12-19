using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupermarketPos.Domain.Entities;

namespace SupermarketPos.Infrastructure.Persistence;

public sealed class PosDbContext : DbContext
{
	public DbSet<Product> Products => Set<Product>();

	public DbSet<Category> Categories => Set<Category>();

	public DbSet<User> Users => Set<User>();

	public DbSet<Sale> Sales => Set<Sale>();

	public DbSet<SaleLine> SaleLines => Set<SaleLine>();

	public DbSet<AppSettings> Settings => Set<AppSettings>();

	public PosDbContext(DbContextOptions<PosDbContext> options)
		: base(options)
	{
	}

	protected override void OnModelCreating(ModelBuilder b)
	{
		b.Entity(delegate(EntityTypeBuilder<Category> e)
		{
			e.HasKey((Category c) => c.Id);
			e.Property((Category c) => c.Name).IsRequired().HasMaxLength(100);
		});
		b.Entity(delegate(EntityTypeBuilder<Product> e)
		{
			e.HasKey((Product p) => p.Id);
			e.Property((Product p) => p.Barcode).IsRequired().HasMaxLength(64);
			e.HasIndex((Product p) => p.Barcode).IsUnique();
			e.Property((Product p) => p.Name).IsRequired().HasMaxLength(200);
			e.Property((Product p) => p.UnitPrice).HasColumnType("TEXT");
			e.Property((Product p) => p.VatRate).HasColumnType("TEXT");
			e.Property((Product p) => p.StockQuantity).HasColumnType("TEXT");
			e.Property((Product p) => p.ImagePath).HasMaxLength(500);
			e.HasOne((Product p) => p.Category).WithMany().HasForeignKey((Product p) => p.CategoryId)
				.OnDelete(DeleteBehavior.Restrict);
		});
		b.Entity(delegate(EntityTypeBuilder<User> e)
		{
			e.HasKey((User u) => u.Id);
			e.Property((User u) => u.Username).IsRequired().HasMaxLength(64);
			e.HasIndex((User u) => u.Username).IsUnique();
			e.Property((User u) => u.PasswordHash).IsRequired();
			e.Property((User u) => u.DisplayName).IsRequired().HasMaxLength(100);
			e.Property((User u) => u.Role).HasConversion<string>();
		});
		b.Entity(delegate(EntityTypeBuilder<Sale> e)
		{
			e.HasKey((Sale s) => s.Id);
			e.HasIndex((Sale s) => s.ClientSaleId).IsUnique();
			e.Property((Sale s) => s.ReceiptNo).IsRequired().HasMaxLength(32);
			e.HasIndex((Sale s) => s.ReceiptNo).IsUnique();
			e.Property((Sale s) => s.CashierName).HasMaxLength(100);
			e.Property((Sale s) => s.GrossTotal).HasColumnType("TEXT");
			e.Property((Sale s) => s.NetTotal).HasColumnType("TEXT");
			e.Property((Sale s) => s.VatTotal).HasColumnType("TEXT");
			e.Property((Sale s) => s.PaymentMethod).IsRequired().HasMaxLength(8);
			e.Property((Sale s) => s.AmountPaid).HasColumnType("TEXT");
			e.Property((Sale s) => s.CashTendered).HasColumnType("TEXT");
			e.Property((Sale s) => s.ChangeGiven).HasColumnType("TEXT");
			e.Ignore((Sale s) => s.VatBreakdown);
			e.HasMany((Sale s) => s.Lines).WithOne().HasForeignKey((SaleLine l) => l.SaleId)
				.OnDelete(DeleteBehavior.Cascade);
			e.Navigation((Sale s) => s.Lines).HasField("_lines").UsePropertyAccessMode(PropertyAccessMode.Field);
		});
		b.Entity(delegate(EntityTypeBuilder<SaleLine> e)
		{
			e.HasKey((SaleLine l) => l.Id);
			e.Property((SaleLine l) => l.Barcode).HasMaxLength(64);
			e.Property((SaleLine l) => l.Name).IsRequired().HasMaxLength(200);
			e.Property((SaleLine l) => l.UnitPrice).HasColumnType("TEXT");
			e.Property((SaleLine l) => l.VatRate).HasColumnType("TEXT");
			e.Property((SaleLine l) => l.Quantity).HasColumnType("TEXT");
			e.Property((SaleLine l) => l.LineGross).HasColumnType("TEXT");
			e.Property((SaleLine l) => l.DiscountDescription).HasMaxLength(64);
			e.Ignore((SaleLine l) => l.NetAmount);
			e.Ignore((SaleLine l) => l.VatAmount);
		});
		b.Entity(delegate(EntityTypeBuilder<AppSettings> e)
		{
			e.HasKey((AppSettings s) => s.Id);
			e.Property((AppSettings s) => s.StoreName).IsRequired().HasMaxLength(150);
			e.Property((AppSettings s) => s.StoreAddress).HasMaxLength(300);
			e.Property((AppSettings s) => s.Language).HasMaxLength(5);
			e.Property((AppSettings s) => s.LowStockThreshold).HasColumnType("TEXT");
			e.Property((AppSettings s) => s.VatRatesCsv).IsRequired().HasMaxLength(100);
			e.Ignore((AppSettings s) => s.VatRates);
		});
	}
}
