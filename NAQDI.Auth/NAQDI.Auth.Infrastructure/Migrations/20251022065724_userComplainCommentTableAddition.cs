using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Auth.Infrastructure.Migrations
{
    public partial class userComplainCommentTableAddition : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ComplainComment",
                columns: table => new
                {
                    CreateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    CreateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    UpdateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    UpdateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ComplainId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComplainComment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ComplainComment_Complain_ComplainId",
                        column: x => x.ComplainId,
                        principalTable: "Complain",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "CreateDate",
                value: new DateTime(2025, 10, 22, 9, 57, 22, 394, DateTimeKind.Local).AddTicks(8188));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "CreateDate",
                value: new DateTime(2025, 10, 22, 9, 57, 22, 394, DateTimeKind.Local).AddTicks(8281));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "CreateDate",
                value: new DateTime(2025, 10, 22, 9, 57, 22, 394, DateTimeKind.Local).AddTicks(8303));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "CreateDate",
                value: new DateTime(2025, 10, 22, 9, 57, 22, 394, DateTimeKind.Local).AddTicks(8317));

            migrationBuilder.CreateIndex(
                name: "IX_ComplainComment_ComplainId",
                table: "ComplainComment",
                column: "ComplainId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ComplainComment");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "CreateDate",
                value: new DateTime(2025, 10, 22, 9, 50, 20, 846, DateTimeKind.Local).AddTicks(4930));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "CreateDate",
                value: new DateTime(2025, 10, 22, 9, 50, 20, 846, DateTimeKind.Local).AddTicks(4950));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "CreateDate",
                value: new DateTime(2025, 10, 22, 9, 50, 20, 846, DateTimeKind.Local).AddTicks(4954));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "CreateDate",
                value: new DateTime(2025, 10, 22, 9, 50, 20, 846, DateTimeKind.Local).AddTicks(4958));
        }
    }
}
