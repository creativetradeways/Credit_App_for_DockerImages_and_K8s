using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Auth.Infrastructure.Migrations
{
    public partial class DefChangePassRoutes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoleClaims",
                columns: new[] { "Id", "ClaimType", "ClaimValue", "RoleId" },
                values: new object[,]
                {
                    { 79, "Permission", "/changepassword", "1" },
                    { 80, "Permission", "/changepassword", "2" },
                    { 81, "Permission", "/changepassword", "3" },
                    { 82, "Permission", "/changepassword", "4" },
                    { 83, "Permission", "/changepassword", "5" },
                    { 84, "Permission", "/changepassword", "6" },
                    { 85, "Permission", "/changepassword", "7" }
                });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "CreateDate",
                value: new DateTime(2026, 2, 2, 11, 26, 7, 252, DateTimeKind.Local).AddTicks(8691));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "CreateDate",
                value: new DateTime(2026, 2, 2, 11, 26, 7, 252, DateTimeKind.Local).AddTicks(8711));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "CreateDate",
                value: new DateTime(2026, 2, 2, 11, 26, 7, 252, DateTimeKind.Local).AddTicks(8716));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "CreateDate",
                value: new DateTime(2026, 2, 2, 11, 26, 7, 252, DateTimeKind.Local).AddTicks(8721));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "CreateDate",
                value: new DateTime(2026, 2, 2, 11, 26, 7, 252, DateTimeKind.Local).AddTicks(8737));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6",
                column: "CreateDate",
                value: new DateTime(2026, 2, 2, 11, 26, 7, 252, DateTimeKind.Local).AddTicks(8748));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7",
                column: "CreateDate",
                value: new DateTime(2026, 2, 2, 11, 26, 7, 252, DateTimeKind.Local).AddTicks(8752));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "CreateDate",
                value: new DateTime(2026, 1, 20, 17, 1, 40, 187, DateTimeKind.Local).AddTicks(5222));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "CreateDate",
                value: new DateTime(2026, 1, 20, 17, 1, 40, 187, DateTimeKind.Local).AddTicks(5252));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "CreateDate",
                value: new DateTime(2026, 1, 20, 17, 1, 40, 187, DateTimeKind.Local).AddTicks(5257));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "CreateDate",
                value: new DateTime(2026, 1, 20, 17, 1, 40, 187, DateTimeKind.Local).AddTicks(5262));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "CreateDate",
                value: new DateTime(2026, 1, 20, 17, 1, 40, 187, DateTimeKind.Local).AddTicks(5279));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6",
                column: "CreateDate",
                value: new DateTime(2026, 1, 20, 17, 1, 40, 187, DateTimeKind.Local).AddTicks(5284));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7",
                column: "CreateDate",
                value: new DateTime(2026, 1, 20, 17, 1, 40, 187, DateTimeKind.Local).AddTicks(5288));
        }
    }
}
