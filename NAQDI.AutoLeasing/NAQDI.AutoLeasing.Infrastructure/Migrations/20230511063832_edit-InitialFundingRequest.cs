using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.AutoLeasing.Infrastructure.Migrations
{
    public partial class editInitialFundingRequest : Migration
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
                name: "ClientUnitNo",
                table: "InitialFundingRequest");

            migrationBuilder.RenameColumn(
                name: "LoanAmount",
                table: "InitialFundingRequest",
                newName: "VehicleValue");

            migrationBuilder.RenameColumn(
                name: "ClientZipCode",
                table: "InitialFundingRequest",
                newName: "VehicleModelYear");

            migrationBuilder.RenameColumn(
                name: "ClientStreet",
                table: "InitialFundingRequest",
                newName: "VehicleModel");

            migrationBuilder.RenameColumn(
                name: "ClientDistrict",
                table: "InitialFundingRequest",
                newName: "VehicleMaker");

            migrationBuilder.RenameColumn(
                name: "ClientCityCode",
                table: "InitialFundingRequest",
                newName: "StructureNo");

            migrationBuilder.RenameColumn(
                name: "ClientCity",
                table: "InitialFundingRequest",
                newName: "QuotationNo");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "VehicleValue",
                table: "InitialFundingRequest",
                newName: "LoanAmount");

            migrationBuilder.RenameColumn(
                name: "VehicleModelYear",
                table: "InitialFundingRequest",
                newName: "ClientZipCode");

            migrationBuilder.RenameColumn(
                name: "VehicleModel",
                table: "InitialFundingRequest",
                newName: "ClientStreet");

            migrationBuilder.RenameColumn(
                name: "VehicleMaker",
                table: "InitialFundingRequest",
                newName: "ClientDistrict");

            migrationBuilder.RenameColumn(
                name: "StructureNo",
                table: "InitialFundingRequest",
                newName: "ClientCityCode");

            migrationBuilder.RenameColumn(
                name: "QuotationNo",
                table: "InitialFundingRequest",
                newName: "ClientCity");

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

            migrationBuilder.AddColumn<int>(
                name: "ClientUnitNo",
                table: "InitialFundingRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
