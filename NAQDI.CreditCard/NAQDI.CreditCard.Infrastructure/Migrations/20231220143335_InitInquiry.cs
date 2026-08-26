using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.CreditCard.Infrastructure.Migrations
{
    public partial class InitInquiry : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            

            migrationBuilder.CreateTable(
                name: "InitInquiry",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ClientDateOfBirth = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    YakeenId = table.Column<long>(type: "bigint", nullable: true),
                    DakhleeId = table.Column<long>(type: "bigint", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    ProductTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InitInquiry", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InitInquiry_ProductType_ProductTypeId",
                        column: x => x.ProductTypeId,
                        principalTable: "ProductType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InitInquiry_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_InitInquiry_ProductTypeId",
                table: "InitInquiry",
                column: "ProductTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_InitInquiry_UserId",
                table: "InitInquiry",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropTable(
                name: "InitInquiry");
        }
    }
}
