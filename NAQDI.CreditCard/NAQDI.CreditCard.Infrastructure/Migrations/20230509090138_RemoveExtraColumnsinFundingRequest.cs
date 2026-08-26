using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.CreditCard.Infrastructure.Migrations
{
    public partial class RemoveExtraColumnsinFundingRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
            //    name: "ClientAdditionalNumber",
            //    table: "InitialFundingRequest");

            //migrationBuilder.DropColumn(
            //    name: "ClientBuildingNo",
            //    table: "InitialFundingRequest");

            //migrationBuilder.DropColumn(
            //    name: "ClientCity",
            //    table: "InitialFundingRequest");

            //migrationBuilder.DropColumn(
            //    name: "ClientCityCode",
            //    table: "InitialFundingRequest");

            //migrationBuilder.DropColumn(
            //    name: "ClientDistrict",
            //    table: "InitialFundingRequest");

            //migrationBuilder.DropColumn(
            //    name: "ClientStreet",
            //    table: "InitialFundingRequest");

            //migrationBuilder.DropColumn(
            //    name: "ClientUnitNo",
            //    table: "InitialFundingRequest");

            //migrationBuilder.DropColumn(
            //    name: "ClientZipCode",
            //    table: "InitialFundingRequest");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<string>(
            //    name: "ClientAdditionalNumber",
            //    table: "InitialFundingRequest",
            //    type: "nvarchar(max)",
            //    nullable: true);

            //migrationBuilder.AddColumn<int>(
            //    name: "ClientBuildingNo",
            //    table: "InitialFundingRequest",
            //    type: "int",
            //    nullable: false,
            //    defaultValue: 0);

            //migrationBuilder.AddColumn<string>(
            //    name: "ClientCity",
            //    table: "InitialFundingRequest",
            //    type: "nvarchar(max)",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "ClientCityCode",
            //    table: "InitialFundingRequest",
            //    type: "nvarchar(max)",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "ClientDistrict",
            //    table: "InitialFundingRequest",
            //    type: "nvarchar(max)",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "ClientStreet",
            //    table: "InitialFundingRequest",
            //    type: "nvarchar(max)",
            //    nullable: true);

            //migrationBuilder.AddColumn<int>(
            //    name: "ClientUnitNo",
            //    table: "InitialFundingRequest",
            //    type: "int",
            //    nullable: false,
            //    defaultValue: 0);

            //migrationBuilder.AddColumn<int>(
            //    name: "ClientZipCode",
            //    table: "InitialFundingRequest",
            //    type: "int",
            //    nullable: false,
            //    defaultValue: 0);
        }
    }
}
