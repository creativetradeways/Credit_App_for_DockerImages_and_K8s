using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.AutoLeasing.Infrastructure.Migrations
{
    public partial class FixColName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AttachmntNameEn",
                table: "AttachmentToUpload",
                newName: "AttachmentNameEn");

            migrationBuilder.RenameColumn(
                name: "AttachmntNameAr",
                table: "AttachmentToUpload",
                newName: "AttachmentNameAr");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AttachmentNameEn",
                table: "AttachmentToUpload",
                newName: "AttachmntNameEn");

            migrationBuilder.RenameColumn(
                name: "AttachmentNameAr",
                table: "AttachmentToUpload",
                newName: "AttachmntNameAr");
        }
    }
}
