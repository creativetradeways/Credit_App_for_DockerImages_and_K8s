using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Auth.Infrastructure.Migrations
{
    public partial class addedFinanceUserRoleSeedValue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoleClaims",
                columns: new[] { "Id", "ClaimType", "ClaimValue", "RoleId" },
                values: new object[] { 40, "Permission", "/financeuserslist", "1" });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "CreateDate",
                value: new DateTime(2025, 11, 26, 14, 39, 23, 724, DateTimeKind.Local).AddTicks(1453));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "CreateDate",
                value: new DateTime(2025, 11, 26, 14, 39, 23, 724, DateTimeKind.Local).AddTicks(1476));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "CreateDate", "Name" },
                values: new object[] { new DateTime(2025, 11, 26, 14, 39, 23, 724, DateTimeKind.Local).AddTicks(1487), "Finance Department Manager" });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "CreateDate",
                value: new DateTime(2025, 11, 26, 14, 39, 23, 724, DateTimeKind.Local).AddTicks(1493));

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "CreateDate", "CreateUser", "CreateUserName", "DeleteUserId", "IsAdmin", "IsDeleted", "Name", "NormalizedName", "UpdateDate", "UpdateUser", "UpdateUserName" },
                values: new object[] { "5", null, new DateTime(2025, 11, 26, 14, 39, 23, 724, DateTimeKind.Local).AddTicks(1497), null, "System", null, null, false, "Finance Department User", "FINANCE DEPARTMENT USER", null, null, null });

            migrationBuilder.InsertData(
                table: "AspNetRoleClaims",
                columns: new[] { "Id", "ClaimType", "ClaimValue", "RoleId" },
                values: new object[,]
                {
                    { 41, "Permission", "/dashboard", "5" },
                    { 42, "Permission", "/adduser", "5" },
                    { 43, "Permission", "/userdata", "5" },
                    { 44, "Permission", "/usertickets", "5" },
                    { 45, "Permission", "/invoices", "5" },
                    { 46, "Permission", "/emails", "5" },
                    { 47, "Permission", "/sms", "5" },
                    { 48, "Permission", "/providers", "5" },
                    { 49, "Permission", "/commissioncalculator", "5" },
                    { 50, "Permission", "/complaintslist", "5" },
                    { 51, "Permission", "/FinancingContractsReport", "5" },
                    { 52, "Permission", "/FinanceApplicationsReportSubmitted", "5" },
                    { 53, "Permission", "/FinanceApplicationsReportRejected", "5" },
                    { 54, "Permission", "/ActivitiesClassificationsReport", "5" },
                    { 55, "Permission", "/RevenueFeeCommissionReport", "5" },
                    { 56, "Permission", "/RequestsReport", "5" },
                    { 57, "Permission", "/UserJourneyReport", "5" },
                    { 58, "Permission", "/RptInvPopup", "5" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserTickets_CreateUser",
                table: "UserTickets",
                column: "CreateUser");

            migrationBuilder.AddForeignKey(
                name: "FK_UserTickets_AspNetUsers_CreateUser",
                table: "UserTickets",
                column: "CreateUser",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserTickets_AspNetUsers_CreateUser",
                table: "UserTickets");

            migrationBuilder.DropIndex(
                name: "IX_UserTickets_CreateUser",
                table: "UserTickets");

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "CreateDate",
                value: new DateTime(2025, 11, 9, 17, 10, 25, 737, DateTimeKind.Local).AddTicks(8574));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "CreateDate",
                value: new DateTime(2025, 11, 9, 17, 10, 25, 737, DateTimeKind.Local).AddTicks(8592));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "CreateDate", "Name" },
                values: new object[] { new DateTime(2025, 11, 9, 17, 10, 25, 737, DateTimeKind.Local).AddTicks(8596), "Finance Department" });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "CreateDate",
                value: new DateTime(2025, 11, 9, 17, 10, 25, 737, DateTimeKind.Local).AddTicks(8600));
        }
    }
}
