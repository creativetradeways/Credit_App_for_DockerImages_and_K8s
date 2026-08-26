using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.CreditCard.Infrastructure.Migrations
{
    public partial class AddMissingCol : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Commission",
                table: "UserCreditCard");

            migrationBuilder.DropColumn(
                name: "IsCommissionTransfered",
                table: "UserCreditCard");

            migrationBuilder.RenameColumn(
                name: "CommissionTransferedDate",
                table: "UserCreditCard",
                newName: "TransferDate");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeliverProduct",
                table: "UserCreditCard",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreditCardFeatures",
                table: "FundingResponse",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeliverProduct",
                table: "UserCreditCard");

            migrationBuilder.DropColumn(
                name: "CreditCardFeatures",
                table: "FundingResponse");

            migrationBuilder.RenameColumn(
                name: "TransferDate",
                table: "UserCreditCard",
                newName: "CommissionTransferedDate");

            migrationBuilder.AddColumn<decimal>(
                name: "Commission",
                table: "UserCreditCard",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "IsCommissionTransfered",
                table: "UserCreditCard",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
