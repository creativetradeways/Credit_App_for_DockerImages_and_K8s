using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class SeedJobSector : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameEn",
                value: "Government");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "شبه حكومى", "Quasi-governmental" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "خاص", "Private" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "عسكرى", "Military" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "متقاعد", "Retired" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "ضابط", "Officer" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "موظف بنك", "Banker" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مؤسسة", "Corporation" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "طالب", "Student" });

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "JobSector",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[] { 10, 10, true, "أخرى", "Other" });

            migrationBuilder.UpdateData(
                table: "Provider",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreateDate",
                value: new DateTime(2024, 11, 4, 14, 21, 11, 420, DateTimeKind.Local).AddTicks(2320));

            migrationBuilder.UpdateData(
                table: "Provider",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreateDate",
                value: new DateTime(2024, 11, 4, 14, 21, 11, 420, DateTimeKind.Local).AddTicks(2475));

            migrationBuilder.UpdateData(
                table: "Provider",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreateDate",
                value: new DateTime(2024, 11, 4, 14, 21, 11, 420, DateTimeKind.Local).AddTicks(2493));

            migrationBuilder.UpdateData(
                table: "Provider",
                keyColumn: "Id",
                keyValue: 4L,
                column: "CreateDate",
                value: new DateTime(2024, 11, 4, 14, 21, 11, 420, DateTimeKind.Local).AddTicks(2508));

            migrationBuilder.UpdateData(
                table: "Provider",
                keyColumn: "Id",
                keyValue: 5L,
                column: "CreateDate",
                value: new DateTime(2024, 11, 4, 14, 21, 11, 420, DateTimeKind.Local).AddTicks(2547));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameEn",
                value: "Goverment");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "خاص", "Private" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "عسكرى", "Military" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "متقاعد", "Retired" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "ضابط", "Officer" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "موظف بنك", "Banker" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مؤسسة", "Corporation" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "طالب", "Student" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "أخرى", "Other" });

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
    }
}
