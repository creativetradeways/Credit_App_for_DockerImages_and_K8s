using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class NewColumnsInInquiryRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "AnnualNetAdditionalIncome",
                schema: "Inq",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfJoiningWork",
                schema: "Inq",
                table: "InquiryRequest",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "HasAdditionalIncome",
                schema: "Inq",
                table: "InquiryRequest",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "JobTitle",
                schema: "Inq",
                table: "InquiryRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MortgageRedf",
                schema: "Inq",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AnnualNetAdditionalIncome",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "DateOfJoiningWork",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "HasAdditionalIncome",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "JobTitle",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "MortgageRedf",
                schema: "Inq",
                table: "InquiryRequest");
        }
    }
}
