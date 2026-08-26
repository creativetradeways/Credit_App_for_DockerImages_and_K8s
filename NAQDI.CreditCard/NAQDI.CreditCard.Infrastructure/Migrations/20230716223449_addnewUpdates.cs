using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.CreditCard.Infrastructure.Migrations
{
    public partial class addnewUpdates : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TimeOfDeposited",
                table: "FinalApprovalResponse",
                newName: "LoanStartDate");

            migrationBuilder.RenameColumn(
                name: "DueDate",
                table: "FinalApprovalResponse",
                newName: "LoanEndDate");

            migrationBuilder.AddColumn<DateTime>(
                name: "FirstPayment",
                table: "FundingResponse",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "RequierdOpenAccount",
                table: "FundingResponse",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SalaryAccount",
                table: "FundingResponse",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ThereIsAccount",
                table: "FundingResponse",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "AdminFees",
                table: "FinalApprovalResponse",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "CreditCardFeatures",
                table: "FinalApprovalResponse",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreditCardType",
                table: "FinalApprovalResponse",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "FirstPayment",
                table: "FinalApprovalResponse",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "QuotationNo",
                table: "FinalApprovalResponse",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdditionalNumber",
                table: "FinalApprovalRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BuildingNumber",
                table: "FinalApprovalRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "FinalApprovalRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "City_L2",
                table: "FinalApprovalRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClientFinanceProviderCode",
                table: "FinalApprovalRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClientIBAN",
                table: "FinalApprovalRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "District",
                table: "FinalApprovalRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "District_L2",
                table: "FinalApprovalRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Latitude",
                table: "FinalApprovalRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Longitude",
                table: "FinalApprovalRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostCode",
                table: "FinalApprovalRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Street",
                table: "FinalApprovalRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Street_L2",
                table: "FinalApprovalRequest",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitNumber",
                table: "FinalApprovalRequest",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FirstPayment",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "RequierdOpenAccount",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "SalaryAccount",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "ThereIsAccount",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "AdminFees",
                table: "FinalApprovalResponse");

            migrationBuilder.DropColumn(
                name: "CreditCardFeatures",
                table: "FinalApprovalResponse");

            migrationBuilder.DropColumn(
                name: "CreditCardType",
                table: "FinalApprovalResponse");

            migrationBuilder.DropColumn(
                name: "FirstPayment",
                table: "FinalApprovalResponse");

            migrationBuilder.DropColumn(
                name: "QuotationNo",
                table: "FinalApprovalResponse");

            migrationBuilder.DropColumn(
                name: "AdditionalNumber",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "BuildingNumber",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "City",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "City_L2",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "ClientFinanceProviderCode",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "ClientIBAN",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "District",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "District_L2",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "PostCode",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "Street",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "Street_L2",
                table: "FinalApprovalRequest");

            migrationBuilder.DropColumn(
                name: "UnitNumber",
                table: "FinalApprovalRequest");

            migrationBuilder.RenameColumn(
                name: "LoanStartDate",
                table: "FinalApprovalResponse",
                newName: "TimeOfDeposited");

            migrationBuilder.RenameColumn(
                name: "LoanEndDate",
                table: "FinalApprovalResponse",
                newName: "DueDate");
        }
    }
}
