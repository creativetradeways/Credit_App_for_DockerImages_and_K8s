using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class enhancementOfInvoiceTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CommissionFixedAmount",
                schema: "Aprv",
                table: "Invoice",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CommissionPercentage",
                schema: "Aprv",
                table: "Invoice",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CommissionValueWithOutVAT",
                schema: "Aprv",
                table: "Invoice",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "IsPercenctage",
                schema: "Aprv",
                table: "Invoice",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<long>(
                name: "ProductTypeId",
                schema: "Aprv",
                table: "Invoice",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalCommissionValue",
                schema: "Aprv",
                table: "Invoice",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "VatRatio",
                schema: "Aprv",
                table: "Invoice",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "VatValue",
                schema: "Aprv",
                table: "Invoice",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CommissionFixedAmount",
                schema: "Aprv",
                table: "Invoice");

            migrationBuilder.DropColumn(
                name: "CommissionPercentage",
                schema: "Aprv",
                table: "Invoice");

            migrationBuilder.DropColumn(
                name: "CommissionValueWithOutVAT",
                schema: "Aprv",
                table: "Invoice");

            migrationBuilder.DropColumn(
                name: "IsPercenctage",
                schema: "Aprv",
                table: "Invoice");

            migrationBuilder.DropColumn(
                name: "ProductTypeId",
                schema: "Aprv",
                table: "Invoice");

            migrationBuilder.DropColumn(
                name: "TotalCommissionValue",
                schema: "Aprv",
                table: "Invoice");

            migrationBuilder.DropColumn(
                name: "VatRatio",
                schema: "Aprv",
                table: "Invoice");

            migrationBuilder.DropColumn(
                name: "VatValue",
                schema: "Aprv",
                table: "Invoice");
        }
    }
}
