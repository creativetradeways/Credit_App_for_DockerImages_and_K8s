using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Auth.Infrastructure.Migrations
{
    public partial class TestIdentityCondiguartion22 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_AspNetRoles_ApplicationRoleId",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "ApplicationRoleId",
                table: "AspNetUsers",
                newName: "ApplicationRole<string>Id");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUsers_ApplicationRoleId",
                table: "AspNetUsers",
                newName: "IX_AspNetUsers_ApplicationRole<string>Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_AspNetRoles_ApplicationRole<string>Id",
                table: "AspNetUsers",
                column: "ApplicationRole<string>Id",
                principalTable: "AspNetRoles",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_AspNetRoles_ApplicationRole<string>Id",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "ApplicationRole<string>Id",
                table: "AspNetUsers",
                newName: "ApplicationRoleId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUsers_ApplicationRole<string>Id",
                table: "AspNetUsers",
                newName: "IX_AspNetUsers_ApplicationRoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_AspNetRoles_ApplicationRoleId",
                table: "AspNetUsers",
                column: "ApplicationRoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id");
        }
    }
}
