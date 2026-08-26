using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.CreditCard.Infrastructure.Migrations
{
    public partial class editinquiryrequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClientAdditionalNumber",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "ClientBuildingNo",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "ClientCity",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "ClientCityCode",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "ClientDistrict",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "ClientStreet",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "ClientUnitNo",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "ClientZipCode",
                table: "InquiryRequest");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ClientAdditionalNumber",
                table: "InquiryRequest",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClientBuildingNo",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ClientCity",
                table: "InquiryRequest",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClientCityCode",
                table: "InquiryRequest",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClientDistrict",
                table: "InquiryRequest",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClientStreet",
                table: "InquiryRequest",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClientUnitNo",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ClientZipCode",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
