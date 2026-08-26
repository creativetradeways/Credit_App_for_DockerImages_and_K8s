using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class expenses : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "EducationExpenses",
                schema: "Inq",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "FamilyBreadwinner",
                schema: "Inq",
                table: "InquiryRequest",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "FoodBeverageExpenses",
                schema: "Inq",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "HealthCareExpenses",
                schema: "Inq",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "HouseAidExpenses",
                schema: "Inq",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "HousingRentalMonthly",
                schema: "Inq",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "InsuranceExpenses",
                schema: "Inq",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "NoOfChildren",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NoOfDependents",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NoOfOtherDependents",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NoOfWives",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "ObligationstoFamilyOrFriends",
                schema: "Inq",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OtherExpenses",
                schema: "Inq",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ServiceExpenses",
                schema: "Inq",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TransportationExpenses",
                schema: "Inq",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EducationExpenses",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "FamilyBreadwinner",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "FoodBeverageExpenses",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "HealthCareExpenses",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "HouseAidExpenses",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "HousingRentalMonthly",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "InsuranceExpenses",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "NoOfChildren",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "NoOfDependents",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "NoOfOtherDependents",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "NoOfWives",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "ObligationstoFamilyOrFriends",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "OtherExpenses",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "ServiceExpenses",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "TransportationExpenses",
                schema: "Inq",
                table: "InquiryRequest");
        }
    }
}
