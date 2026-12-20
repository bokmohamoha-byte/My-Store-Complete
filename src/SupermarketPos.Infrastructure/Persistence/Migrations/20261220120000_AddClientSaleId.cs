using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SupermarketPos.Infrastructure.Persistence.Migrations;

[DbContext(typeof(PosDbContext))]
[Migration("20261220120000_AddClientSaleId")]
public partial class AddClientSaleId : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "ClientSaleId",
            table: "Sales",
            type: "TEXT",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Sales_ClientSaleId",
            table: "Sales",
            column: "ClientSaleId",
            unique: true,
            filter: "\"ClientSaleId\" IS NOT NULL");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(name: "IX_Sales_ClientSaleId", table: "Sales");
        migrationBuilder.DropColumn(name: "ClientSaleId", table: "Sales");
    }
}
