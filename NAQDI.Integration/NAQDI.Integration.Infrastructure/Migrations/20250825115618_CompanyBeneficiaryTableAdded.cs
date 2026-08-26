using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Integration.Infrastructure.Migrations
{
    public partial class CompanyBeneficiaryTableAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Lkp");

            migrationBuilder.CreateTable(
                name: "CompanyBeneficiary",
                schema: "Lkp",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BeneficiaryName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IBAN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SWIFTCODE = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyBeneficiary", x => x.Id);
                });

           

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "CompanyBeneficiary",
                columns: new[] { "Id", "Address1", "Address2", "Address3", "BeneficiaryName", "IBAN", "SWIFTCODE" },
                values: new object[] { 1, "P.O. Box 50001, Riyadh", "KSA", null, "SNB", "SNB123456", "SNB7854" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CompanyBeneficiary",
                schema: "Lkp");

           
        }
    }
}
