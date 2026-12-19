using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;

namespace SupermarketPos.Infrastructure.Persistence.Migrations;

[DbContext(typeof(PosDbContext))]
[Migration("20260615231107_InitialCreate")]
public class InitialCreate : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.CreateTable("Categories", delegate(ColumnsBuilder table)
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("INTEGER").Annotation("Sqlite:Autoincrement", true);
			int? maxLength = 100;
			return new
			{
				Id = id,
				Name = table.Column<string>("TEXT", null, maxLength)
			};
		}, null, table =>
		{
			table.PrimaryKey("PK_Categories", x => x.Id);
		});
		migrationBuilder.CreateTable("Sales", delegate(ColumnsBuilder table)
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("INTEGER").Annotation("Sqlite:Autoincrement", true);
			int? maxLength = 32;
			OperationBuilder<AddColumnOperation> receiptNo = table.Column<string>("TEXT", null, maxLength);
			OperationBuilder<AddColumnOperation> createdAt = table.Column<DateTime>("TEXT");
			OperationBuilder<AddColumnOperation> cashierId = table.Column<int>("INTEGER");
			maxLength = 100;
			OperationBuilder<AddColumnOperation> cashierName = table.Column<string>("TEXT", null, maxLength);
			OperationBuilder<AddColumnOperation> grossTotal = table.Column<decimal>("TEXT");
			OperationBuilder<AddColumnOperation> netTotal = table.Column<decimal>("TEXT");
			OperationBuilder<AddColumnOperation> vatTotal = table.Column<decimal>("TEXT");
			maxLength = 8;
			return new
			{
				Id = id,
				ReceiptNo = receiptNo,
				CreatedAt = createdAt,
				CashierId = cashierId,
				CashierName = cashierName,
				GrossTotal = grossTotal,
				NetTotal = netTotal,
				VatTotal = vatTotal,
				PaymentMethod = table.Column<string>("TEXT", null, maxLength),
				AmountPaid = table.Column<decimal>("TEXT"),
				CashTendered = table.Column<decimal>("TEXT", null, null, rowVersion: false, null, nullable: true),
				ChangeGiven = table.Column<decimal>("TEXT", null, null, rowVersion: false, null, nullable: true)
			};
		}, null, table =>
		{
			table.PrimaryKey("PK_Sales", x => x.Id);
		});
		migrationBuilder.CreateTable("Settings", delegate(ColumnsBuilder table)
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("INTEGER").Annotation("Sqlite:Autoincrement", true);
			int? maxLength = 150;
			OperationBuilder<AddColumnOperation> storeName = table.Column<string>("TEXT", null, maxLength);
			maxLength = 300;
			OperationBuilder<AddColumnOperation> storeAddress = table.Column<string>("TEXT", null, maxLength);
			maxLength = 5;
			OperationBuilder<AddColumnOperation> language = table.Column<string>("TEXT", null, maxLength);
			OperationBuilder<AddColumnOperation> lowStockThreshold = table.Column<decimal>("TEXT");
			maxLength = 100;
			return new
			{
				Id = id,
				StoreName = storeName,
				StoreAddress = storeAddress,
				Language = language,
				LowStockThreshold = lowStockThreshold,
				VatRatesCsv = table.Column<string>("TEXT", null, maxLength)
			};
		}, null, table =>
		{
			table.PrimaryKey("PK_Settings", x => x.Id);
		});
		migrationBuilder.CreateTable("Users", delegate(ColumnsBuilder table)
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("INTEGER").Annotation("Sqlite:Autoincrement", true);
			int? maxLength = 64;
			OperationBuilder<AddColumnOperation> username = table.Column<string>("TEXT", null, maxLength);
			OperationBuilder<AddColumnOperation> passwordHash = table.Column<string>("TEXT");
			maxLength = 100;
			return new
			{
				Id = id,
				Username = username,
				PasswordHash = passwordHash,
				DisplayName = table.Column<string>("TEXT", null, maxLength),
				Role = table.Column<string>("TEXT")
			};
		}, null, table =>
		{
			table.PrimaryKey("PK_Users", x => x.Id);
		});
		migrationBuilder.CreateTable("Products", delegate(ColumnsBuilder table)
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("INTEGER").Annotation("Sqlite:Autoincrement", true);
			int? maxLength = 64;
			OperationBuilder<AddColumnOperation> barcode = table.Column<string>("TEXT", null, maxLength);
			maxLength = 200;
			return new
			{
				Id = id,
				Barcode = barcode,
				Name = table.Column<string>("TEXT", null, maxLength),
				UnitPrice = table.Column<decimal>("TEXT"),
				VatRate = table.Column<decimal>("TEXT"),
				Unit = table.Column<int>("INTEGER"),
				StockQuantity = table.Column<decimal>("TEXT"),
				CategoryId = table.Column<int>("INTEGER")
			};
		}, null, table =>
		{
			table.PrimaryKey("PK_Products", x => x.Id);
			table.ForeignKey("FK_Products_Categories_CategoryId", x => x.CategoryId, "Categories", "Id", null, ReferentialAction.NoAction, ReferentialAction.Restrict);
		});
		migrationBuilder.CreateTable("SaleLines", delegate(ColumnsBuilder table)
		{
			OperationBuilder<AddColumnOperation> id = table.Column<int>("INTEGER").Annotation("Sqlite:Autoincrement", true);
			OperationBuilder<AddColumnOperation> saleId = table.Column<int>("INTEGER");
			OperationBuilder<AddColumnOperation> productId = table.Column<int>("INTEGER");
			int? maxLength = 64;
			OperationBuilder<AddColumnOperation> barcode = table.Column<string>("TEXT", null, maxLength);
			maxLength = 200;
			OperationBuilder<AddColumnOperation> name = table.Column<string>("TEXT", null, maxLength);
			OperationBuilder<AddColumnOperation> unitPrice = table.Column<decimal>("TEXT");
			OperationBuilder<AddColumnOperation> vatRate = table.Column<decimal>("TEXT");
			OperationBuilder<AddColumnOperation> quantity = table.Column<decimal>("TEXT");
			maxLength = 64;
			return new
			{
				Id = id,
				SaleId = saleId,
				ProductId = productId,
				Barcode = barcode,
				Name = name,
				UnitPrice = unitPrice,
				VatRate = vatRate,
				Quantity = quantity,
				DiscountDescription = table.Column<string>("TEXT", null, maxLength, rowVersion: false, null, nullable: true),
				LineGross = table.Column<decimal>("TEXT")
			};
		}, null, table =>
		{
			table.PrimaryKey("PK_SaleLines", x => x.Id);
			table.ForeignKey("FK_SaleLines_Sales_SaleId", x => x.SaleId, "Sales", "Id", null, ReferentialAction.NoAction, ReferentialAction.Cascade);
		});
		migrationBuilder.CreateIndex("IX_Products_Barcode", "Products", "Barcode", null, unique: true);
		migrationBuilder.CreateIndex("IX_Products_CategoryId", "Products", "CategoryId");
		migrationBuilder.CreateIndex("IX_SaleLines_SaleId", "SaleLines", "SaleId");
		migrationBuilder.CreateIndex("IX_Sales_ReceiptNo", "Sales", "ReceiptNo", null, unique: true);
		migrationBuilder.CreateIndex("IX_Users_Username", "Users", "Username", null, unique: true);
	}

	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.DropTable("Products");
		migrationBuilder.DropTable("SaleLines");
		migrationBuilder.DropTable("Settings");
		migrationBuilder.DropTable("Users");
		migrationBuilder.DropTable("Categories");
		migrationBuilder.DropTable("Sales");
	}

	protected override void BuildTargetModel(ModelBuilder modelBuilder)
	{
		modelBuilder.HasAnnotation("ProductVersion", "8.0.28");
		modelBuilder.Entity("SupermarketPos.Domain.Entities.AppSettings", delegate(EntityTypeBuilder b)
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
			b.Property<string>("Language").IsRequired().HasMaxLength(5)
				.HasColumnType("TEXT");
			b.Property<decimal>("LowStockThreshold").HasColumnType("TEXT");
			b.Property<string>("StoreAddress").IsRequired().HasMaxLength(300)
				.HasColumnType("TEXT");
			b.Property<string>("StoreName").IsRequired().HasMaxLength(150)
				.HasColumnType("TEXT");
			b.Property<string>("VatRatesCsv").IsRequired().HasMaxLength(100)
				.HasColumnType("TEXT");
			b.HasKey("Id");
			b.ToTable("Settings");
		});
		modelBuilder.Entity("SupermarketPos.Domain.Entities.Category", delegate(EntityTypeBuilder b)
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
			b.Property<string>("Name").IsRequired().HasMaxLength(100)
				.HasColumnType("TEXT");
			b.HasKey("Id");
			b.ToTable("Categories");
		});
		modelBuilder.Entity("SupermarketPos.Domain.Entities.Product", delegate(EntityTypeBuilder b)
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
			b.Property<string>("Barcode").IsRequired().HasMaxLength(64)
				.HasColumnType("TEXT");
			b.Property<int>("CategoryId").HasColumnType("INTEGER");
			b.Property<string>("Name").IsRequired().HasMaxLength(200)
				.HasColumnType("TEXT");
			b.Property<decimal>("StockQuantity").HasColumnType("TEXT");
			b.Property<int>("Unit").HasColumnType("INTEGER");
			b.Property<decimal>("UnitPrice").HasColumnType("TEXT");
			b.Property<decimal>("VatRate").HasColumnType("TEXT");
			b.HasKey("Id");
			b.HasIndex("Barcode").IsUnique();
			b.HasIndex("CategoryId");
			b.ToTable("Products");
		});
		modelBuilder.Entity("SupermarketPos.Domain.Entities.Sale", delegate(EntityTypeBuilder b)
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
			b.Property<decimal>("AmountPaid").HasColumnType("TEXT");
			b.Property<decimal?>("CashTendered").HasColumnType("TEXT");
			b.Property<int>("CashierId").HasColumnType("INTEGER");
			b.Property<string>("CashierName").IsRequired().HasMaxLength(100)
				.HasColumnType("TEXT");
			b.Property<decimal?>("ChangeGiven").HasColumnType("TEXT");
			b.Property<DateTime>("CreatedAt").HasColumnType("TEXT");
			b.Property<decimal>("GrossTotal").HasColumnType("TEXT");
			b.Property<decimal>("NetTotal").HasColumnType("TEXT");
			b.Property<string>("PaymentMethod").IsRequired().HasMaxLength(8)
				.HasColumnType("TEXT");
			b.Property<string>("ReceiptNo").IsRequired().HasMaxLength(32)
				.HasColumnType("TEXT");
			b.Property<decimal>("VatTotal").HasColumnType("TEXT");
			b.HasKey("Id");
			b.HasIndex("ReceiptNo").IsUnique();
			b.ToTable("Sales");
		});
		modelBuilder.Entity("SupermarketPos.Domain.Entities.SaleLine", delegate(EntityTypeBuilder b)
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
			b.Property<string>("Barcode").IsRequired().HasMaxLength(64)
				.HasColumnType("TEXT");
			b.Property<string>("DiscountDescription").HasMaxLength(64).HasColumnType("TEXT");
			b.Property<decimal>("LineGross").HasColumnType("TEXT");
			b.Property<string>("Name").IsRequired().HasMaxLength(200)
				.HasColumnType("TEXT");
			b.Property<int>("ProductId").HasColumnType("INTEGER");
			b.Property<decimal>("Quantity").HasColumnType("TEXT");
			b.Property<int>("SaleId").HasColumnType("INTEGER");
			b.Property<decimal>("UnitPrice").HasColumnType("TEXT");
			b.Property<decimal>("VatRate").HasColumnType("TEXT");
			b.HasKey("Id");
			b.HasIndex("SaleId");
			b.ToTable("SaleLines");
		});
		modelBuilder.Entity("SupermarketPos.Domain.Entities.User", delegate(EntityTypeBuilder b)
		{
			b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
			b.Property<string>("DisplayName").IsRequired().HasMaxLength(100)
				.HasColumnType("TEXT");
			b.Property<string>("PasswordHash").IsRequired().HasColumnType("TEXT");
			b.Property<string>("Role").IsRequired().HasColumnType("TEXT");
			b.Property<string>("Username").IsRequired().HasMaxLength(64)
				.HasColumnType("TEXT");
			b.HasKey("Id");
			b.HasIndex("Username").IsUnique();
			b.ToTable("Users");
		});
		modelBuilder.Entity("SupermarketPos.Domain.Entities.Product", delegate(EntityTypeBuilder b)
		{
			b.HasOne("SupermarketPos.Domain.Entities.Category", "Category").WithMany().HasForeignKey("CategoryId")
				.OnDelete(DeleteBehavior.Restrict)
				.IsRequired();
			b.Navigation("Category");
		});
		modelBuilder.Entity("SupermarketPos.Domain.Entities.SaleLine", delegate(EntityTypeBuilder b)
		{
			b.HasOne("SupermarketPos.Domain.Entities.Sale", null).WithMany("Lines").HasForeignKey("SaleId")
				.OnDelete(DeleteBehavior.Cascade)
				.IsRequired();
		});
		modelBuilder.Entity("SupermarketPos.Domain.Entities.Sale", delegate(EntityTypeBuilder b)
		{
			b.Navigation("Lines");
		});
	}
}
