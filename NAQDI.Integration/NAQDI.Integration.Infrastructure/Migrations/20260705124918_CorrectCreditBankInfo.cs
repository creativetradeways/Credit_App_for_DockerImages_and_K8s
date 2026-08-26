using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Integration.Infrastructure.Migrations
{
    public partial class CorrectCreditBankInfo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AccountNo",
                schema: "Lkp",
                table: "CompanyBeneficiary",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "CompanyBeneficiary",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AccountNo", "IBAN", "SWIFTCODE" },
                values: new object[] { "19500000476106", "SA6110000019500000476106", "NCBKSAJE" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "HyperPayAmount",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateDate", "UpdateDate" },
                values: new object[] { new DateTime(2026, 7, 5, 15, 49, 18, 434, DateTimeKind.Local).AddTicks(8879), new DateTime(2026, 7, 5, 15, 49, 18, 434, DateTimeKind.Local).AddTicks(8894) });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "HyperPayAmount",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreateDate", "UpdateDate" },
                values: new object[] { new DateTime(2026, 7, 5, 15, 49, 18, 434, DateTimeKind.Local).AddTicks(8907), new DateTime(2026, 7, 5, 15, 49, 18, 434, DateTimeKind.Local).AddTicks(8908) });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "HyperPayAmount",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreateDate", "UpdateDate" },
                values: new object[] { new DateTime(2026, 7, 5, 15, 49, 18, 434, DateTimeKind.Local).AddTicks(8919), new DateTime(2026, 7, 5, 15, 49, 18, 434, DateTimeKind.Local).AddTicks(8919) });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "HyperPayAmount",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreateDate", "UpdateDate" },
                values: new object[] { new DateTime(2026, 7, 5, 15, 49, 18, 434, DateTimeKind.Local).AddTicks(8929), new DateTime(2026, 7, 5, 15, 49, 18, 434, DateTimeKind.Local).AddTicks(8929) });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccountNo",
                schema: "Lkp",
                table: "CompanyBeneficiary");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "CompanyBeneficiary",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "IBAN", "SWIFTCODE" },
                values: new object[] { "SNB123456", "SNB7854" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "HyperPayAmount",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreateDate", "UpdateDate" },
                values: new object[] { new DateTime(2026, 4, 1, 12, 54, 31, 620, DateTimeKind.Local).AddTicks(2463), new DateTime(2026, 4, 1, 12, 54, 31, 620, DateTimeKind.Local).AddTicks(2477) });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "HyperPayAmount",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreateDate", "UpdateDate" },
                values: new object[] { new DateTime(2026, 4, 1, 12, 54, 31, 620, DateTimeKind.Local).AddTicks(2492), new DateTime(2026, 4, 1, 12, 54, 31, 620, DateTimeKind.Local).AddTicks(2492) });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "HyperPayAmount",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreateDate", "UpdateDate" },
                values: new object[] { new DateTime(2026, 4, 1, 12, 54, 31, 620, DateTimeKind.Local).AddTicks(2502), new DateTime(2026, 4, 1, 12, 54, 31, 620, DateTimeKind.Local).AddTicks(2503) });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "HyperPayAmount",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreateDate", "UpdateDate" },
                values: new object[] { new DateTime(2026, 4, 1, 12, 54, 31, 620, DateTimeKind.Local).AddTicks(2512), new DateTime(2026, 4, 1, 12, 54, 31, 620, DateTimeKind.Local).AddTicks(2513) });
        }
    }
}
