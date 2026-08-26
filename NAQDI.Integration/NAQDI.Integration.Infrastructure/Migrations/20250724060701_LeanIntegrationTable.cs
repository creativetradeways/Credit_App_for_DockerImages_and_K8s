using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Integration.Infrastructure.Migrations
{
    public partial class LeanIntegrationTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.EnsureSchema(
                name: "intg");

            migrationBuilder.CreateTable(
                name: "LeanAccessToken",
                schema: "Intg",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Token = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TokenType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Scope = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeanAccessToken", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LeanIbanVerifications",
                schema: "intg",
                columns: table => new
                {
                    CreateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    CreateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    UpdateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    UpdateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Iban = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    IdentificationNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AccountHolderName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IbanOwnershipVerified = table.Column<bool>(type: "bit", nullable: false),
                    SwiftCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    BankCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    BankNameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BankNameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AccountStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    VerificationMethod = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LeanResultsId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeanIbanVerifications", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LeanAccessToken",
                schema: "Intg");

            migrationBuilder.DropTable(
                name: "LeanIbanVerifications",
                schema: "intg");

        }
    }
}
