using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Auth.Infrastructure.Migrations
{
    public partial class userTypeModification : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProductId",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true,
                defaultValue: "1,2,3,4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "CreateDate",
                value: new DateTime(2026, 5, 3, 15, 21, 47, 193, DateTimeKind.Local).AddTicks(9824));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "CreateDate",
                value: new DateTime(2026, 5, 3, 15, 21, 47, 193, DateTimeKind.Local).AddTicks(9855));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "CreateDate",
                value: new DateTime(2026, 5, 3, 15, 21, 47, 193, DateTimeKind.Local).AddTicks(9867));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "CreateDate",
                value: new DateTime(2026, 5, 3, 15, 21, 47, 193, DateTimeKind.Local).AddTicks(9872));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "CreateDate",
                value: new DateTime(2026, 5, 3, 15, 21, 47, 193, DateTimeKind.Local).AddTicks(9876));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6",
                column: "CreateDate",
                value: new DateTime(2026, 5, 3, 15, 21, 47, 193, DateTimeKind.Local).AddTicks(9881));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7",
                column: "CreateDate",
                value: new DateTime(2026, 5, 3, 15, 21, 47, 193, DateTimeKind.Local).AddTicks(9885));

            migrationBuilder.InsertData(
                table: "UserType",
                columns: new[] { "Id", "IsActive", "Name", "NameAr" },
                values: new object[,]
                {
                    { 6, true, "Provider Sales Manager User", "مدير مبيعات" },
                    { 7, true, "Provider Sales Employee User", "موظف مبيعات" }
                });

            migrationBuilder.Sql(
                    "UPDATE AspNetUsers SET ProductId = '1,2,3,4' WHERE ProductId IS NULL");


        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UserType",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "UserType",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "CreateDate",
                value: new DateTime(2026, 4, 2, 10, 38, 52, 74, DateTimeKind.Local).AddTicks(4419));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "CreateDate",
                value: new DateTime(2026, 4, 2, 10, 38, 52, 74, DateTimeKind.Local).AddTicks(4457));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "CreateDate",
                value: new DateTime(2026, 4, 2, 10, 38, 52, 74, DateTimeKind.Local).AddTicks(4462));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "CreateDate",
                value: new DateTime(2026, 4, 2, 10, 38, 52, 74, DateTimeKind.Local).AddTicks(4467));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "CreateDate",
                value: new DateTime(2026, 4, 2, 10, 38, 52, 74, DateTimeKind.Local).AddTicks(4471));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6",
                column: "CreateDate",
                value: new DateTime(2026, 4, 2, 10, 38, 52, 74, DateTimeKind.Local).AddTicks(4476));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7",
                column: "CreateDate",
                value: new DateTime(2026, 4, 2, 10, 38, 52, 74, DateTimeKind.Local).AddTicks(4480));
        }
    }
}
