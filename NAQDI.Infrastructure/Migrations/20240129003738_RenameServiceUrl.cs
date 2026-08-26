using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class RenameServiceUrl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SubmitAttachmentUrl",
                table: "Provider",
                newName: "PLSubmitAttachmentUrl");

            migrationBuilder.RenameColumn(
                name: "QuotaionUrl",
                table: "Provider",
                newName: "PLQuotaionUrl");

            migrationBuilder.RenameColumn(
                name: "InitialQuotaionUrl",
                table: "Provider",
                newName: "PLInitialQuotaionUrl");

            migrationBuilder.RenameColumn(
                name: "ApprovalUrl",
                table: "Provider",
                newName: "PLApprovalUrl");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PLSubmitAttachmentUrl",
                table: "Provider",
                newName: "SubmitAttachmentUrl");

            migrationBuilder.RenameColumn(
                name: "PLQuotaionUrl",
                table: "Provider",
                newName: "QuotaionUrl");

            migrationBuilder.RenameColumn(
                name: "PLInitialQuotaionUrl",
                table: "Provider",
                newName: "InitialQuotaionUrl");

            migrationBuilder.RenameColumn(
                name: "PLApprovalUrl",
                table: "Provider",
                newName: "ApprovalUrl");
        }
    }
}
