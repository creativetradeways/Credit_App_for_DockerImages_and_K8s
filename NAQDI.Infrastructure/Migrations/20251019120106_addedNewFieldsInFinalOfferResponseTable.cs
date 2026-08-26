using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class addedNewFieldsInFinalOfferResponseTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OfferValidity",
                schema: "Fnd",
                table: "FundingResponse",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ProfitAmount",
                schema: "Fnd",
                table: "FundingResponse",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RepaymentAmount",
                schema: "Fnd",
                table: "FundingResponse",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalFees",
                schema: "Fnd",
                table: "FundingResponse",
                type: "decimal(18,2)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OfferValidity",
                schema: "Fnd",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "ProfitAmount",
                schema: "Fnd",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "RepaymentAmount",
                schema: "Fnd",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "TotalFees",
                schema: "Fnd",
                table: "FundingResponse");
        }
    }
}
