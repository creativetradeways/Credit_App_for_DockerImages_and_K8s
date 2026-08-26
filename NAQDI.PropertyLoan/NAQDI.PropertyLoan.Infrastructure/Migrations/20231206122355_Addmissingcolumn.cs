using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.PropertyLoan.Infrastructure.Migrations
{
    public partial class Addmissingcolumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OwnerDOB",
                table: "InquiryRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OwnerNationalId",
                table: "InquiryRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OwnerPhoneNo",
                table: "InquiryRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PropertyValue",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SAQDate",
                table: "InquiryRequest",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "SAQNo",
                table: "InquiryRequest",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OwnerDOB",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "OwnerNationalId",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "OwnerPhoneNo",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "PropertyValue",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "SAQDate",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "SAQNo",
                table: "InquiryRequest");
        }
    }
}
