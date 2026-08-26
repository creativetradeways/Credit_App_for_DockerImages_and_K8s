using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class RenameSomeInquiryRequestFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "hasMortgageSupport",
                schema: "Inq",
                table: "InquiryRequest",
                newName: "HasMortgageSupport");

            migrationBuilder.RenameColumn(
                name: "Totalcurrentloansdeduction",
                schema: "Inq",
                table: "InquiryRequest",
                newName: "Mortgage");

            migrationBuilder.RenameColumn(
                name: "OtherExpenses",
                schema: "Inq",
                table: "InquiryRequest",
                newName: "PersonalFinance");

            migrationBuilder.RenameColumn(
                name: "MiddelNameEn",
                schema: "Inq",
                table: "InquiryRequest",
                newName: "MiddleNameEn");

            migrationBuilder.RenameColumn(
                name: "MiddelNameAr",
                schema: "Inq",
                table: "InquiryRequest",
                newName: "MiddleNameAr");

            migrationBuilder.RenameColumn(
                name: "GovernmentSupportAmount",
                schema: "Inq",
                table: "InquiryRequest",
                newName: "MonthlySupportAmount");

            migrationBuilder.RenameColumn(
                name: "BaiscMonthlySalary",
                schema: "Inq",
                table: "InquiryRequest",
                newName: "BasicMonthlySalary");

            migrationBuilder.AlterColumn<bool>(
                name: "HasAdditionalIncome",
                schema: "Inq",
                table: "InquiryRequest",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);          
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "HasMortgageSupport",
                schema: "Inq",
                table: "InquiryRequest",
                newName: "hasMortgageSupport");

            migrationBuilder.RenameColumn(
                name: "Mortgage",
                schema: "Inq",
                table: "InquiryRequest",
                newName: "Totalcurrentloansdeduction");

            migrationBuilder.RenameColumn(
                name: "PersonalFinance",
                schema: "Inq",
                table: "InquiryRequest",
                newName: "OtherExpenses");

            migrationBuilder.RenameColumn(
                name: "MonthlySupportAmount",
                schema: "Inq",
                table: "InquiryRequest",
                newName: "GovernmentSupportAmount");

            migrationBuilder.RenameColumn(
                name: "MiddleNameEn",
                schema: "Inq",
                table: "InquiryRequest",
                newName: "MiddelNameEn");

            migrationBuilder.RenameColumn(
                name: "MiddleNameAr",
                schema: "Inq",
                table: "InquiryRequest",
                newName: "MiddelNameAr");

            migrationBuilder.RenameColumn(
                name: "BasicMonthlySalary",
                schema: "Inq",
                table: "InquiryRequest",
                newName: "BaiscMonthlySalary");

            migrationBuilder.AlterColumn<bool>(
                name: "HasAdditionalIncome",
                schema: "Inq",
                table: "InquiryRequest",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");
        }
    }
}
