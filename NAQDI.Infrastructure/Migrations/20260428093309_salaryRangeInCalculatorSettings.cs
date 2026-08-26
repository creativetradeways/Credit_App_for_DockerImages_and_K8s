using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class salaryRangeInCalculatorSettings : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "FromSalaryRange",
                schema: "Prv",
                table: "CalculatorSettings",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ToSalaryRange",
                schema: "Prv",
                table: "CalculatorSettings",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FromSalaryRange",
                schema: "Prv",
                table: "CalculatorSettings");

            migrationBuilder.DropColumn(
                name: "ToSalaryRange",
                schema: "Prv",
                table: "CalculatorSettings");
        }
    }
}
