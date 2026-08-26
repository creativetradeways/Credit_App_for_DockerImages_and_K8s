using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class AddServicesUrl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ALInitialQuotaionUrl",
                table: "Provider",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ALQuotaionUrl",
                table: "Provider",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ALSubmitAttachmentUrl",
                table: "Provider",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AlApprovalUrl",
                table: "Provider",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CrdApprovalUrl",
                table: "Provider",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CrdInitialQuotaionUrl",
                table: "Provider",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CrdQuotaionUrl",
                table: "Provider",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CrdSubmitAttachmentUrl",
                table: "Provider",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HLApprovalUrl",
                table: "Provider",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HLInitialQuotaionUrl",
                table: "Provider",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HLQuotaionUrl",
                table: "Provider",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HLSubmitAttachmentUrl",
                table: "Provider",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ALInitialQuotaionUrl",
                table: "Provider");

            migrationBuilder.DropColumn(
                name: "ALQuotaionUrl",
                table: "Provider");

            migrationBuilder.DropColumn(
                name: "ALSubmitAttachmentUrl",
                table: "Provider");

            migrationBuilder.DropColumn(
                name: "AlApprovalUrl",
                table: "Provider");

            migrationBuilder.DropColumn(
                name: "CrdApprovalUrl",
                table: "Provider");

            migrationBuilder.DropColumn(
                name: "CrdInitialQuotaionUrl",
                table: "Provider");

            migrationBuilder.DropColumn(
                name: "CrdQuotaionUrl",
                table: "Provider");

            migrationBuilder.DropColumn(
                name: "CrdSubmitAttachmentUrl",
                table: "Provider");

            migrationBuilder.DropColumn(
                name: "HLApprovalUrl",
                table: "Provider");

            migrationBuilder.DropColumn(
                name: "HLInitialQuotaionUrl",
                table: "Provider");

            migrationBuilder.DropColumn(
                name: "HLQuotaionUrl",
                table: "Provider");

            migrationBuilder.DropColumn(
                name: "HLSubmitAttachmentUrl",
                table: "Provider");
        }
    }
}
