using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.AutoLeasing.Infrastructure.Migrations
{
    public partial class removeDuplicatedFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Allowances",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "ClientDateOfBirth",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "ClientIdExpiryDate",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "ClientIdIssuePlace",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "ClientIdIssuePlaceCode",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "ClientIdTypeCode",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "FirstNameAr",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "FirstNameEn",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "GenderCode",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "LastNameAr",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "LastNameEn",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "MiddleNameAr",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "MiddleNameEn",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "NationalityCode",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "OtherExpenses",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "SocialStatusCode",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "StructureNo",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "Totalcurrentloansdeduction",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "TypeOfDwellingCode",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "TypeOfSalary",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "VehicleMaker",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "VehicleModel",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "VehicleModelYear",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "VehicleValue",
                table: "InitialFundingRequest");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Allowances",
                table: "InitialFundingRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "ClientDateOfBirth",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClientIdExpiryDate",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClientIdIssuePlace",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClientIdIssuePlaceCode",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClientIdTypeCode",
                table: "InitialFundingRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "FirstNameAr",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FirstNameEn",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GenderCode",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastNameAr",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastNameEn",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MiddleNameAr",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MiddleNameEn",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NationalityCode",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "OtherExpenses",
                table: "InitialFundingRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "SocialStatusCode",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StructureNo",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Totalcurrentloansdeduction",
                table: "InitialFundingRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "TypeOfDwellingCode",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "TypeOfSalary",
                table: "InitialFundingRequest",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "VehicleMaker",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VehicleModel",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VehicleModelYear",
                table: "InitialFundingRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VehicleValue",
                table: "InitialFundingRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
