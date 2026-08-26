using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Auth.Infrastructure.Migrations
{
    public partial class AddedRolesForFinanceRequestReport : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoleClaims",
                columns: new[] { "Id", "ClaimType", "ClaimValue", "RoleId" },
                values: new object[,]
                {
                    { 93, "Permission", "/FinanceRequestsReport", "1" },
                    { 94, "Permission", "/FinanceRequestsReport", "3" },
                    { 95, "Permission", "/FinanceRequestsReport", "5" }
                });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "CreateDate",
                value: new DateTime(2026, 3, 10, 16, 48, 29, 744, DateTimeKind.Local).AddTicks(6652));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "CreateDate",
                value: new DateTime(2026, 3, 10, 16, 48, 29, 744, DateTimeKind.Local).AddTicks(6688));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "CreateDate",
                value: new DateTime(2026, 3, 10, 16, 48, 29, 744, DateTimeKind.Local).AddTicks(6701));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "CreateDate",
                value: new DateTime(2026, 3, 10, 16, 48, 29, 744, DateTimeKind.Local).AddTicks(6741));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "CreateDate",
                value: new DateTime(2026, 3, 10, 16, 48, 29, 744, DateTimeKind.Local).AddTicks(6746));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6",
                column: "CreateDate",
                value: new DateTime(2026, 3, 10, 16, 48, 29, 744, DateTimeKind.Local).AddTicks(6750));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7",
                column: "CreateDate",
                value: new DateTime(2026, 3, 10, 16, 48, 29, 744, DateTimeKind.Local).AddTicks(6755));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "CreateDate",
                value: new DateTime(2026, 3, 4, 11, 47, 58, 211, DateTimeKind.Local).AddTicks(2323));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "CreateDate",
                value: new DateTime(2026, 3, 4, 11, 47, 58, 211, DateTimeKind.Local).AddTicks(2355));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "CreateDate",
                value: new DateTime(2026, 3, 4, 11, 47, 58, 211, DateTimeKind.Local).AddTicks(2361));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "CreateDate",
                value: new DateTime(2026, 3, 4, 11, 47, 58, 211, DateTimeKind.Local).AddTicks(2365));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "CreateDate",
                value: new DateTime(2026, 3, 4, 11, 47, 58, 211, DateTimeKind.Local).AddTicks(2370));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6",
                column: "CreateDate",
                value: new DateTime(2026, 3, 4, 11, 47, 58, 211, DateTimeKind.Local).AddTicks(2375));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7",
                column: "CreateDate",
                value: new DateTime(2026, 3, 4, 11, 47, 58, 211, DateTimeKind.Local).AddTicks(2407));
        }
    }
}
