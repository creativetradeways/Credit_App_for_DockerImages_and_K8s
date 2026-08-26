using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.CreditCard.Infrastructure.Migrations
{
    public partial class addSignedLoanContract : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsContractSignedByNafith",
                table: "UserCreditCard",
                type: "bit",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SignedLoanContractAttachments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    CreateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    UpdateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    UpdateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    AttachmentCode = table.Column<int>(type: "int", nullable: false),
                    ReferenceId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SignContractDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsContractSignedByNafith = table.Column<bool>(type: "bit", nullable: true),
                    AttachmentNameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AttachmentNameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserLoanId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SignedLoanContractAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SignedLoanContractAttachments_AttachmentFormat_AttachmentCode",
                        column: x => x.AttachmentCode,
                        principalTable: "AttachmentFormat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SignedLoanContractAttachments_UserCreditCard_UserLoanId",
                        column: x => x.UserLoanId,
                        principalTable: "UserCreditCard",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SignedLoanContractAttachments_AttachmentCode",
                table: "SignedLoanContractAttachments",
                column: "AttachmentCode");

            migrationBuilder.CreateIndex(
                name: "IX_SignedLoanContractAttachments_UserLoanId",
                table: "SignedLoanContractAttachments",
                column: "UserLoanId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SignedLoanContractAttachments");

            migrationBuilder.DropColumn(
                name: "IsContractSignedByNafith",
                table: "UserCreditCard");
        }
    }
}
