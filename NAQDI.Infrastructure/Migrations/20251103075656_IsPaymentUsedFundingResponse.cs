using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class IsPaymentUsedFundingResponse : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsOfferAccepted",
                schema: "Fnd",
                table: "FundingResponse",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPaymentUsed",
                schema: "Fnd",
                table: "FundingResponse",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                schema: "Fnd",
                table: "FundingResponse",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPaymentUsedForRequest",
                schema: "Aprv",
                table: "ApprovementQueue",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsOfferAccepted",
                schema: "Fnd",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "IsPaymentUsed",
                schema: "Fnd",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                schema: "Fnd",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "IsPaymentUsedForRequest",
                schema: "Aprv",
                table: "ApprovementQueue");
        }
    }
}
