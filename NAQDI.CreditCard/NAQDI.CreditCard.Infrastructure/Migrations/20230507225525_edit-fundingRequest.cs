using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.CreditCard.Infrastructure.Migrations
{
    public partial class editfundingRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClientAdditionalNumber",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "ClientBuildingNo",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "ClientCity",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "ClientCityCode",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "ClientDistrict",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "ClientStreet",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "ClientUnitNo",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "ClientZipCode",
                table: "InitialFundingRequest");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "InitialFundingRequest",
                type: "nvarchar(128)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_InitialFundingRequest_UserId",
                table: "InitialFundingRequest",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_InitialFundingRequest_User_UserId",
                table: "InitialFundingRequest",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InitialFundingRequest_User_UserId",
                table: "InitialFundingRequest");

            migrationBuilder.DropIndex(
                name: "IX_InitialFundingRequest_UserId",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "InitialFundingRequest");

            migrationBuilder.AddColumn<string>(
                name: "ClientAdditionalNumber",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClientBuildingNo",
                table: "InitialFundingRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ClientCity",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClientCityCode",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClientDistrict",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClientStreet",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClientUnitNo",
                table: "InitialFundingRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ClientZipCode",
                table: "InitialFundingRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
