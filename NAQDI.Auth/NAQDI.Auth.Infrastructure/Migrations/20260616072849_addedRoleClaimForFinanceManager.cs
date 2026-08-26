using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Auth.Infrastructure.Migrations
{
    public partial class addedRoleClaimForFinanceManager : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoleClaims",
                columns: new[] { "Id", "ClaimType", "ClaimValue", "RoleId" },
                values: new object[] { 103, "Permission", "/financeuserslist", "3" });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "CreateDate",
                value: new DateTime(2026, 6, 16, 10, 28, 47, 29, DateTimeKind.Local).AddTicks(6363));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "CreateDate",
                value: new DateTime(2026, 6, 16, 10, 28, 47, 29, DateTimeKind.Local).AddTicks(6429));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "CreateDate",
                value: new DateTime(2026, 6, 16, 10, 28, 47, 29, DateTimeKind.Local).AddTicks(6440));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "CreateDate",
                value: new DateTime(2026, 6, 16, 10, 28, 47, 29, DateTimeKind.Local).AddTicks(6446));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "CreateDate",
                value: new DateTime(2026, 6, 16, 10, 28, 47, 29, DateTimeKind.Local).AddTicks(6452));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6",
                column: "CreateDate",
                value: new DateTime(2026, 6, 16, 10, 28, 47, 29, DateTimeKind.Local).AddTicks(6457));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7",
                column: "CreateDate",
                value: new DateTime(2026, 6, 16, 10, 28, 47, 29, DateTimeKind.Local).AddTicks(6462));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "CreateDate",
                value: new DateTime(2026, 5, 7, 17, 44, 26, 643, DateTimeKind.Local).AddTicks(6092));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "CreateDate",
                value: new DateTime(2026, 5, 7, 17, 44, 26, 643, DateTimeKind.Local).AddTicks(6126));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "CreateDate",
                value: new DateTime(2026, 5, 7, 17, 44, 26, 643, DateTimeKind.Local).AddTicks(6131));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "CreateDate",
                value: new DateTime(2026, 5, 7, 17, 44, 26, 643, DateTimeKind.Local).AddTicks(6137));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "CreateDate",
                value: new DateTime(2026, 5, 7, 17, 44, 26, 643, DateTimeKind.Local).AddTicks(6148));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6",
                column: "CreateDate",
                value: new DateTime(2026, 5, 7, 17, 44, 26, 643, DateTimeKind.Local).AddTicks(6154));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7",
                column: "CreateDate",
                value: new DateTime(2026, 5, 7, 17, 44, 26, 643, DateTimeKind.Local).AddTicks(6158));
        }
    }
}
