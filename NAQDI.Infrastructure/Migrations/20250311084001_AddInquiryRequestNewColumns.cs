using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class AddInquiryRequestNewColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ConsumerFinance",
                schema: "Inq",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CreditCardsLimit",
                schema: "Inq",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "GovernmentSupportAmount",
                schema: "Inq",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "HousingAllowance",
                schema: "Inq",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "MilitaryRankCode",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<decimal>(
                name: "MonthlyCarObligation",
                schema: "Inq",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OtherAllowance",
                schema: "Inq",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalMonthlyExpenses",
                schema: "Inq",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TransportationAllowance",
                schema: "Inq",
                table: "InquiryRequest",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateIndex(
                name: "IX_InquiryRequest_MilitaryRankCode",
                schema: "Inq",
                table: "InquiryRequest",
                column: "MilitaryRankCode");

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_MilitaryJobTitle_MilitaryRankCode",
                schema: "Inq",
                table: "InquiryRequest",
                column: "MilitaryRankCode",
                principalSchema: "Lkp",
                principalTable: "MilitaryJobTitle",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_MilitaryJobTitle_MilitaryRankCode",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropIndex(
                name: "IX_InquiryRequest_MilitaryRankCode",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "ConsumerFinance",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "CreditCardsLimit",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "GovernmentSupportAmount",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "HousingAllowance",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "MilitaryRankCode",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "MonthlyCarObligation",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "OtherAllowance",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "TotalMonthlyExpenses",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.DropColumn(
                name: "TransportationAllowance",
                schema: "Inq",
                table: "InquiryRequest");
        }
    }
}
