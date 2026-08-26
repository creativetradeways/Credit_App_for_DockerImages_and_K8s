using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations.NaqdiLog
{
    public partial class AddProductTypeIDLogDb : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProductTypeId",
                table: "SmsIntegrations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProductTypeId",
                table: "ProfileLog",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProductTypeId",
                table: "PrividerNotificationLog",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProductTypeId",
                table: "LookupLog",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProductTypeId",
                table: "InquiryLog",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProductTypeId",
                table: "FundingRequestLog",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProductTypeId",
                table: "FinalApprovalLog",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProductTypeId",
                table: "FileLogs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProductTypeId",
                table: "AccountCreationLog",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductTypeId",
                table: "SmsIntegrations");

            migrationBuilder.DropColumn(
                name: "ProductTypeId",
                table: "ProfileLog");

            migrationBuilder.DropColumn(
                name: "ProductTypeId",
                table: "PrividerNotificationLog");

            migrationBuilder.DropColumn(
                name: "ProductTypeId",
                table: "LookupLog");

            migrationBuilder.DropColumn(
                name: "ProductTypeId",
                table: "InquiryLog");

            migrationBuilder.DropColumn(
                name: "ProductTypeId",
                table: "FundingRequestLog");

            migrationBuilder.DropColumn(
                name: "ProductTypeId",
                table: "FinalApprovalLog");

            migrationBuilder.DropColumn(
                name: "ProductTypeId",
                table: "FileLogs");

            migrationBuilder.DropColumn(
                name: "ProductTypeId",
                table: "AccountCreationLog");
        }
    }
}
