using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Integration.Infrastructure.Migrations
{
    public partial class HyperPayAmountTableModified : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                schema: "Lkp",
                table: "HyperPayAmount",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreateUser",
                schema: "Lkp",
                table: "HyperPayAmount",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                schema: "Lkp",
                table: "HyperPayAmount",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "UpdateUser",
                schema: "Lkp",
                table: "HyperPayAmount",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "HyperPayAmount",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateDate", "CreateUser", "UpdateDate", "UpdateUser" },
                values: new object[] { new DateTime(2026, 4, 1, 12, 54, 31, 620, DateTimeKind.Local).AddTicks(2463), "System", new DateTime(2026, 4, 1, 12, 54, 31, 620, DateTimeKind.Local).AddTicks(2477), "System" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "HyperPayAmount",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreateDate", "CreateUser", "UpdateDate", "UpdateUser" },
                values: new object[] { new DateTime(2026, 4, 1, 12, 54, 31, 620, DateTimeKind.Local).AddTicks(2492), "System", new DateTime(2026, 4, 1, 12, 54, 31, 620, DateTimeKind.Local).AddTicks(2492), "System" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "HyperPayAmount",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreateDate", "CreateUser", "UpdateDate", "UpdateUser" },
                values: new object[] { new DateTime(2026, 4, 1, 12, 54, 31, 620, DateTimeKind.Local).AddTicks(2502), "System", new DateTime(2026, 4, 1, 12, 54, 31, 620, DateTimeKind.Local).AddTicks(2503), "System" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "HyperPayAmount",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreateDate", "CreateUser", "UpdateDate", "UpdateUser" },
                values: new object[] { new DateTime(2026, 4, 1, 12, 54, 31, 620, DateTimeKind.Local).AddTicks(2512), "System", new DateTime(2026, 4, 1, 12, 54, 31, 620, DateTimeKind.Local).AddTicks(2513), "System" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreateDate",
                schema: "Lkp",
                table: "HyperPayAmount");

            migrationBuilder.DropColumn(
                name: "CreateUser",
                schema: "Lkp",
                table: "HyperPayAmount");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                schema: "Lkp",
                table: "HyperPayAmount");

            migrationBuilder.DropColumn(
                name: "UpdateUser",
                schema: "Lkp",
                table: "HyperPayAmount");
        }
    }
}
