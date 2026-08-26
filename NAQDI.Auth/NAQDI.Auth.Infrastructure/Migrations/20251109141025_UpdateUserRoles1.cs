using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Auth.Infrastructure.Migrations
{
    public partial class UpdateUserRoles1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 1,
                column: "ClaimValue",
                value: "/complaintslist");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 11,
                column: "ClaimValue",
                value: "/FinancingContractsReport");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 12,
                column: "ClaimValue",
                value: "/FinanceApplicationsReportSubmitted");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "ClaimValue", "RoleId" },
                values: new object[] { "/FinanceApplicationsReportRejected", "1" });

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "ClaimValue", "RoleId" },
                values: new object[] { "/ActivitiesClassificationsReport", "1" });

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "ClaimValue", "RoleId" },
                values: new object[] { "/RevenueFeeCommissionReport", "1" });

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "ClaimValue", "RoleId" },
                values: new object[] { "/RequestsReport", "1" });

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "ClaimValue", "RoleId" },
                values: new object[] { "/UserJourneyReport", "1" });

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "ClaimValue", "RoleId" },
                values: new object[] { "/RptInvPopup", "1" });

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 19,
                column: "ClaimValue",
                value: "/dashboard");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 20,
                column: "ClaimValue",
                value: "/adduser");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 21,
                column: "ClaimValue",
                value: "/userdata");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 22,
                column: "ClaimValue",
                value: "/emails");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 23,
                column: "ClaimValue",
                value: "/sms");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 24,
                column: "ClaimValue",
                value: "/providers");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 25,
                column: "RoleId",
                value: "2");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "ClaimValue", "RoleId" },
                values: new object[] { "/FinancingContractsReport", "2" });

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "ClaimValue", "RoleId" },
                values: new object[] { "/FinanceApplicationsReportSubmitted", "2" });

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "ClaimValue", "RoleId" },
                values: new object[] { "/FinanceApplicationsReportRejected", "2" });

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "ClaimValue", "RoleId" },
                values: new object[] { "/ActivitiesClassificationsReport", "2" });

            migrationBuilder.InsertData(
                table: "AspNetRoleClaims",
                columns: new[] { "Id", "ClaimType", "ClaimValue", "RoleId" },
                values: new object[,]
                {
                    { 30, "Permission", "/RevenueFeeCommissionReport", "2" },
                    { 31, "Permission", "/RequestsReport", "2" },
                    { 32, "Permission", "/UserJourneyReport", "2" },
                    { 33, "Permission", "/RptInvPopup", "2" },
                    { 34, "Permission", "/commissioncalculator", "3" },
                    { 35, "Permission", "/invoices", "3" },
                    { 36, "Permission", "/RevenueFeeCommissionReport", "3" },
                    { 37, "Permission", "/RptInvPopup", "3" },
                    { 38, "Permission", "/usertickets", "4" },
                    { 39, "Permission", "/complaintslist", "4" }
                });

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
                columns: new[] { "CreateDate", "NormalizedName" },
                values: new object[] { new DateTime(2025, 11, 9, 17, 10, 25, 737, DateTimeKind.Local).AddTicks(8592), "BUSINESS DEVELOPMENT DEPARTMENT" });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "CreateDate", "NormalizedName" },
                values: new object[] { new DateTime(2025, 11, 9, 17, 10, 25, 737, DateTimeKind.Local).AddTicks(8596), "FINANCE DEPARTMENT" });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "CreateDate",
                value: new DateTime(2025, 11, 9, 17, 10, 25, 737, DateTimeKind.Local).AddTicks(8600));

            //     migrationBuilder.InsertData(
            //table: "AspNetRoleClaims",
            //columns: new[] { "Id", "ClaimType", "ClaimValue", "RoleId" },
            //values: new object[,]
            //{
            //     // Role 1 Claims
            //     { 1, "Permission", "/dashboard", "1" },
            //     { 2, "Permission", "/adduser", "1" },
            //     { 3, "Permission", "/userdata", "1" },
            //     { 4, "Permission", "/usertickets", "1" },
            //     { 5, "Permission", "/invoices", "1" },
            //     { 6, "Permission", "/emails", "1" },
            //     { 7, "Permission", "/sms", "1" },
            //     { 8, "Permission", "/providers", "1" },
            //     { 9, "Permission", "/commissioncalculator", "1" },
            //     { 10, "Permission", "/complaintslist", "1" },
            //     { 11, "Permission", "/FinancingContractsReport", "1" },
            //     { 12, "Permission", "/FinanceApplicationsReportSubmitted", "1" },
            //     { 13, "Permission", "/FinanceApplicationsReportRejected", "1" },
            //     { 14, "Permission", "/ActivitiesClassificationsReport", "1" },
            //     { 15, "Permission", "/RevenueFeeCommissionReport", "1" },
            //     { 16, "Permission", "/RequestsReport", "1" },
            //     { 17, "Permission", "/UserJourneyReport", "1" },
            //     { 18, "Permission", "/RptInvPopup", "1" },

            //     // Role 2 Claims
            //     { 19, "Permission", "/dashboard", "2" },
            //     { 20, "Permission", "/adduser", "2" },
            //     { 21, "Permission", "/userdata", "2" },
            //     { 22, "Permission", "/emails", "2" },
            //     { 23, "Permission", "/sms", "2" },
            //     { 24, "Permission", "/providers", "2" },
            //     { 25, "Permission", "/commissioncalculator", "2" },
            //     { 26, "Permission", "/FinancingContractsReport", "2" },
            //     { 27, "Permission", "/FinanceApplicationsReportSubmitted", "2" },
            //     { 28, "Permission", "/FinanceApplicationsReportRejected", "2" },
            //     { 29, "Permission", "/ActivitiesClassificationsReport", "2" },
            //     { 30, "Permission", "/RevenueFeeCommissionReport", "2" },
            //     { 31, "Permission", "/RequestsReport", "2" },
            //     { 32, "Permission", "/UserJourneyReport", "2" },
            //     { 33, "Permission", "/RptInvPopup", "2" },

            //     // Role 3 Claims
            //     { 34, "Permission", "/commissioncalculator", "3" },
            //     { 35, "Permission", "/invoices", "3" },
            //     { 36, "Permission", "/RevenueFeeCommissionReport", "3" },
            //     { 37, "Permission", "/RptInvPopup", "3" },

            //     // Role 4 Claims
            //     { 38, "Permission", "/usertickets", "4" },
            //     { 39, "Permission", "/complaintslist", "4" }
            //});


        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 10,
                column: "ClaimValue",
                value: "/reports");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 11,
                column: "ClaimValue",
                value: "/complaintslist");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 12,
                column: "ClaimValue",
                value: "/");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "ClaimValue", "RoleId" },
                values: new object[] { "/dashboard", "2" });

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "ClaimValue", "RoleId" },
                values: new object[] { "/adduser", "2" });

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "ClaimValue", "RoleId" },
                values: new object[] { "/userdata", "2" });

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "ClaimValue", "RoleId" },
                values: new object[] { "/", "2" });

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "ClaimValue", "RoleId" },
                values: new object[] { "/", "2" });

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "ClaimValue", "RoleId" },
                values: new object[] { "/emails", "2" });

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 19,
                column: "ClaimValue",
                value: "/sms");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 20,
                column: "ClaimValue",
                value: "/providers");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 21,
                column: "ClaimValue",
                value: "/commissioncalculator");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 22,
                column: "ClaimValue",
                value: "/reports");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 23,
                column: "ClaimValue",
                value: "/");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 24,
                column: "ClaimValue",
                value: "/");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 25,
                column: "RoleId",
                value: "3");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "ClaimValue", "RoleId" },
                values: new object[] { "/invoices", "3" });

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "ClaimValue", "RoleId" },
                values: new object[] { "/reports", "3" });

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "ClaimValue", "RoleId" },
                values: new object[] { "/tickets", "4" });

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "ClaimValue", "RoleId" },
                values: new object[] { "/complaintslist", "4" });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "CreateDate",
                value: new DateTime(2025, 11, 2, 11, 21, 33, 964, DateTimeKind.Local).AddTicks(3196));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                columns: new[] { "CreateDate", "NormalizedName" },
                values: new object[] { new DateTime(2025, 11, 2, 11, 21, 33, 964, DateTimeKind.Local).AddTicks(3225), "BUSINESS" });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                columns: new[] { "CreateDate", "NormalizedName" },
                values: new object[] { new DateTime(2025, 11, 2, 11, 21, 33, 964, DateTimeKind.Local).AddTicks(3230), "FINANCE" });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "CreateDate",
                value: new DateTime(2025, 11, 2, 11, 21, 33, 964, DateTimeKind.Local).AddTicks(3234));
        }
    }
}
