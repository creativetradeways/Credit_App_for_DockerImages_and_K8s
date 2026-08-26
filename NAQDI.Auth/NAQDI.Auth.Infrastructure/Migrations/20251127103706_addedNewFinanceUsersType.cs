using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Auth.Infrastructure.Migrations
{
    public partial class addedNewFinanceUsersType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "CreateDate",
                value: new DateTime(2025, 11, 27, 13, 37, 4, 84, DateTimeKind.Local).AddTicks(6852));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "CreateDate",
                value: new DateTime(2025, 11, 27, 13, 37, 4, 84, DateTimeKind.Local).AddTicks(6915));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "CreateDate",
                value: new DateTime(2025, 11, 27, 13, 37, 4, 84, DateTimeKind.Local).AddTicks(6929));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "CreateDate",
                value: new DateTime(2025, 11, 27, 13, 37, 4, 84, DateTimeKind.Local).AddTicks(6947));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "CreateDate",
                value: new DateTime(2025, 11, 27, 13, 37, 4, 84, DateTimeKind.Local).AddTicks(6953));

            migrationBuilder.InsertData(
                table: "UserType",
                columns: new[] { "Id", "IsActive", "Name", "NameAr" },
                values: new object[] { 5, true, "Finance User", "مستخدم قسم المالية" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UserType",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "CreateDate",
                value: new DateTime(2025, 11, 27, 12, 3, 48, 250, DateTimeKind.Local).AddTicks(447));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "CreateDate",
                value: new DateTime(2025, 11, 27, 12, 3, 48, 250, DateTimeKind.Local).AddTicks(488));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "CreateDate",
                value: new DateTime(2025, 11, 27, 12, 3, 48, 250, DateTimeKind.Local).AddTicks(495));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "CreateDate",
                value: new DateTime(2025, 11, 27, 12, 3, 48, 250, DateTimeKind.Local).AddTicks(500));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "CreateDate",
                value: new DateTime(2025, 11, 27, 12, 3, 48, 250, DateTimeKind.Local).AddTicks(505));
        }
    }
}
