using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Auth.Infrastructure.Migrations
{
    public partial class AddUserRoleClaims : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "CreateDate", "CreateUser", "CreateUserName", "DeleteUserId", "IsAdmin", "IsDeleted", "Name", "NormalizedName", "UpdateDate", "UpdateUser", "UpdateUserName" },
                values: new object[,]
                {
                    { "1", null, new DateTime(2025, 10, 12, 17, 53, 50, 625, DateTimeKind.Local).AddTicks(9171), null, "System", null, null, false, "Administrator", "ADMINISTRATOR", null, null, null },
                    { "2", null, new DateTime(2025, 10, 12, 17, 53, 50, 625, DateTimeKind.Local).AddTicks(9194), null, "System", null, null, false, "Business", "BUSINESS", null, null, null },
                    { "3", null, new DateTime(2025, 10, 12, 17, 53, 50, 625, DateTimeKind.Local).AddTicks(9201), null, "System", null, null, false, "Accountant", "ACCOUNTANT", null, null, null },
                    { "4", null, new DateTime(2025, 10, 12, 17, 53, 50, 625, DateTimeKind.Local).AddTicks(9206), null, "System", null, null, false, "Customer Service", "CUSTOMER SERVICE", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "AspNetRoleClaims",
                columns: new[] { "Id", "ClaimType", "ClaimValue", "RoleId" },
                values: new object[,]
                {
                    { 1, "Permission", "/dashboard", "2" },
                    { 2, "Permission", "/adduser", "2" },
                    { 3, "Permission", "/userdata", "2" },
                    { 4, "Permission", "/usertickets", "1" },
                    { 5, "Permission", "/invoices", "1" },
                    { 6, "Permission", "/emails", "1" },
                    { 7, "Permission", "/sms", "1" },
                    { 8, "Permission", "/providers", "1" },
                    { 9, "Permission", "/commissioncalculator", "1" },
                    { 10, "Permission", "/reports", "1" },
                    { 11, "Permission", "/complaintslist", "1" },
                    { 12, "Permission", "/", "1" },
                    { 13, "Permission", "/dashboard", "2" },
                    { 14, "Permission", "/adduser", "2" },
                    { 15, "Permission", "/userdata", "2" },
                    { 16, "Permission", "/usertickets", "2" },
                    { 17, "Permission", "/invoices", "2" },
                    { 18, "Permission", "/emails", "2" },
                    { 19, "Permission", "/sms", "2" },
                    { 20, "Permission", "/providers", "2" },
                    { 21, "Permission", "/commissioncalculator", "2" },
                    { 22, "Permission", "/reports", "2" },
                    { 23, "Permission", "/complaintslist", "2" },
                    { 24, "Permission", "/", "2" },
                    { 25, "Permission", "/reports", "3" },
                    { 26, "Permission", "/userdata", "4" },
                    { 27, "Permission", "/tickets", "4" },
                    { 28, "Permission", "/complaintslist", "4" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4");
        }
    }
}
