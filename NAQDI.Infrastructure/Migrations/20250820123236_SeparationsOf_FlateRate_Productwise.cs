using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class SeparationsOf_FlateRate_Productwise : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FlatRate",
                schema: "Prv",
                table: "CalculatorSettings",
                newName: "Pl_FlatRate");

            migrationBuilder.AddColumn<decimal>(
                name: "Al_FlatRate",
                schema: "Prv",
                table: "CalculatorSettings",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Ml_FlatRate",
                schema: "Prv",
                table: "CalculatorSettings",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Al_FlatRate",
                schema: "Prv",
                table: "CalculatorSettings");

            migrationBuilder.DropColumn(
                name: "Ml_FlatRate",
                schema: "Prv",
                table: "CalculatorSettings");

            migrationBuilder.RenameColumn(
                name: "Pl_FlatRate",
                schema: "Prv",
                table: "CalculatorSettings",
                newName: "FlatRate");
        }
    }
}
