using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Integration.Infrastructure.Migrations
{
    public partial class LeanIntegrationUniqueColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "IdentificationNumber",
                schema: "intg",
                table: "LeanIbanVerifications",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LeanIbanVerifications_Iban_IdentificationNumber",
                schema: "intg",
                table: "LeanIbanVerifications",
                columns: new[] { "Iban", "IdentificationNumber" },
                unique: true,
                filter: "[IdentificationNumber] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LeanIbanVerifications_Iban_IdentificationNumber",
                schema: "intg",
                table: "LeanIbanVerifications");

            migrationBuilder.AlterColumn<string>(
                name: "IdentificationNumber",
                schema: "intg",
                table: "LeanIbanVerifications",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);
        }
    }
}
