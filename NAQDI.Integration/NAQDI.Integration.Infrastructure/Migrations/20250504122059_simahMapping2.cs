using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Integration.Infrastructure.Migrations
{
    public partial class simahMapping2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClientReport",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.AddColumn<decimal>(
                name: "AutoleaseLoan",
                schema: "Intg",
                table: "SimahClient",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "AutoleaseLoanOutstading",
                schema: "Intg",
                table: "SimahClient",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "BuyNowPayLater",
                schema: "Intg",
                table: "SimahClient",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ChecksOutstading",
                schema: "Intg",
                table: "SimahClient",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CreditCardLoan",
                schema: "Intg",
                table: "SimahClient",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CreditCardLoanOutstading",
                schema: "Intg",
                table: "SimahClient",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "InsuranceOutstading",
                schema: "Intg",
                table: "SimahClient",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OtherFinancialOutstading",
                schema: "Intg",
                table: "SimahClient",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PersonalLoan",
                schema: "Intg",
                table: "SimahClient",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PersonalLoanOutstading",
                schema: "Intg",
                table: "SimahClient",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PropertyLoan",
                schema: "Intg",
                table: "SimahClient",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PropertyLoanOutstading",
                schema: "Intg",
                table: "SimahClient",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "Score",
                schema: "Intg",
                table: "SimahClient",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "ServicesOutstading",
                schema: "Intg",
                table: "SimahClient",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalLiablilites",
                schema: "Intg",
                table: "SimahClient",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalOutstanding",
                schema: "Intg",
                table: "SimahClient",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AutoleaseLoan",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "AutoleaseLoanOutstading",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "BuyNowPayLater",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "ChecksOutstading",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "CreditCardLoan",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "CreditCardLoanOutstading",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "InsuranceOutstading",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "OtherFinancialOutstading",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "PersonalLoan",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "PersonalLoanOutstading",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "PropertyLoan",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "PropertyLoanOutstading",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "Score",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "ServicesOutstading",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "TotalLiablilites",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "TotalOutstanding",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.AddColumn<string>(
                name: "ClientReport",
                schema: "Intg",
                table: "SimahClient",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
