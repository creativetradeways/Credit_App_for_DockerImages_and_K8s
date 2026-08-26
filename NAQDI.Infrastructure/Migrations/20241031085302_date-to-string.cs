using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class datetostring : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "SAQDate",
                schema: "Inq",
                table: "InquiryRequest",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.UpdateData(
                table: "Provider",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreateDate",
                value: new DateTime(2024, 10, 31, 11, 53, 0, 386, DateTimeKind.Local).AddTicks(9618));

            migrationBuilder.UpdateData(
                table: "Provider",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreateDate",
                value: new DateTime(2024, 10, 31, 11, 53, 0, 386, DateTimeKind.Local).AddTicks(9706));

            migrationBuilder.UpdateData(
                table: "Provider",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreateDate",
                value: new DateTime(2024, 10, 31, 11, 53, 0, 386, DateTimeKind.Local).AddTicks(9724));

            migrationBuilder.UpdateData(
                table: "Provider",
                keyColumn: "Id",
                keyValue: 4L,
                column: "CreateDate",
                value: new DateTime(2024, 10, 31, 11, 53, 0, 386, DateTimeKind.Local).AddTicks(9740));

            migrationBuilder.UpdateData(
                table: "Provider",
                keyColumn: "Id",
                keyValue: 5L,
                column: "CreateDate",
                value: new DateTime(2024, 10, 31, 11, 53, 0, 386, DateTimeKind.Local).AddTicks(9752));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "SAQDate",
                schema: "Inq",
                table: "InquiryRequest",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "Provider",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreateDate",
                value: new DateTime(2024, 10, 22, 12, 50, 22, 549, DateTimeKind.Local).AddTicks(7691));

            migrationBuilder.UpdateData(
                table: "Provider",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreateDate",
                value: new DateTime(2024, 10, 22, 12, 50, 22, 549, DateTimeKind.Local).AddTicks(7778));

            migrationBuilder.UpdateData(
                table: "Provider",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreateDate",
                value: new DateTime(2024, 10, 22, 12, 50, 22, 549, DateTimeKind.Local).AddTicks(7797));

            migrationBuilder.UpdateData(
                table: "Provider",
                keyColumn: "Id",
                keyValue: 4L,
                column: "CreateDate",
                value: new DateTime(2024, 10, 22, 12, 50, 22, 549, DateTimeKind.Local).AddTicks(7811));

            migrationBuilder.UpdateData(
                table: "Provider",
                keyColumn: "Id",
                keyValue: 5L,
                column: "CreateDate",
                value: new DateTime(2024, 10, 22, 12, 50, 22, 549, DateTimeKind.Local).AddTicks(7851));
        }
    }
}
