using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class dakhleeChanges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmploymentStatus",
                schema: "Intg",
                table: "DakhleeClient");

            migrationBuilder.AddColumn<long>(
                name: "DakhleeId",
                schema: "Fnd",
                table: "FundingRequest",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AlterColumn<int>(
                name: "WorkingMonths",
                schema: "Intg",
                table: "DakhleeClient",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "Intg",
                table: "DakhleeClient",
                type: "bit",
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "Prp",
                table: "AqarProvider",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreateDate",
                value: new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreateDate",
                value: new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreateDate",
                value: new DateTime(2025, 5, 8, 15, 55, 53, 92, DateTimeKind.Local).AddTicks(184));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreateDate",
                value: new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 4L,
                column: "CreateDate",
                value: new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 5L,
                column: "CreateDate",
                value: new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DakhleeId",
                schema: "Fnd",
                table: "FundingRequest");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "Intg",
                table: "DakhleeClient");

            migrationBuilder.AlterColumn<string>(
                name: "WorkingMonths",
                schema: "Intg",
                table: "DakhleeClient",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmploymentStatus",
                schema: "Intg",
                table: "DakhleeClient",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "Prp",
                table: "AqarProvider",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreateDate",
                value: new DateTime(2025, 5, 4, 15, 17, 54, 617, DateTimeKind.Local).AddTicks(2419));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreateDate",
                value: new DateTime(2025, 5, 4, 15, 17, 54, 617, DateTimeKind.Local).AddTicks(2708));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreateDate",
                value: new DateTime(2025, 5, 4, 15, 17, 54, 617, DateTimeKind.Local).AddTicks(3012));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreateDate",
                value: new DateTime(2025, 5, 4, 15, 17, 54, 617, DateTimeKind.Local).AddTicks(3116));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 4L,
                column: "CreateDate",
                value: new DateTime(2025, 5, 4, 15, 17, 54, 617, DateTimeKind.Local).AddTicks(3209));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 5L,
                column: "CreateDate",
                value: new DateTime(2025, 5, 4, 15, 17, 54, 617, DateTimeKind.Local).AddTicks(3397));
        }
    }
}
