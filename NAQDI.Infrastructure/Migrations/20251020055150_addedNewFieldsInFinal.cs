using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class addedNewFieldsInFinal : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OfferID",
                schema: "Fnd",
                table: "FundingResponse",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OfferID",
                schema: "Aprv",
                table: "ApprovementQueue",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OfferID",
                schema: "Fnd",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "OfferID",
                schema: "Aprv",
                table: "ApprovementQueue");
        }
    }
}
