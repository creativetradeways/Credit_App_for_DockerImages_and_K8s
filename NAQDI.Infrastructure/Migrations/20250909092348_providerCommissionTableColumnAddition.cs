using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class providerCommissionTableColumnAddition : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "AmountTo",
                schema: "Prv",
                table: "ProviderCommission",
                type: "decimal(10,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AmountFrom",
                schema: "Prv",
                table: "ProviderCommission",
                type: "decimal(10,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "Commission",
                schema: "Prv",
                table: "ProviderCommission",
                type: "decimal(10,3)",
                nullable: false,
                defaultValue: 0m);

           
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            
            migrationBuilder.DropColumn(
                name: "Commission",
                schema: "Prv",
                table: "ProviderCommission");

            migrationBuilder.AlterColumn<decimal>(
                name: "AmountTo",
                schema: "Prv",
                table: "ProviderCommission",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,3)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AmountFrom",
                schema: "Prv",
                table: "ProviderCommission",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,3)");
        }
    }
}
