using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class DelTitleFromMilitaryJobTitleTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Title",
                schema: "Lkp",
                table: "MilitaryJobTitle");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "جندي");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "جندي أول");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "عريف");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "وكيل رقيب");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameAr",
                value: "رقيب");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 6,
                column: "NameAr",
                value: "رقيب أول");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 7,
                column: "NameAr",
                value: "رئيس رقباء");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 8,
                column: "NameAr",
                value: "ملازم");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 9,
                column: "NameAr",
                value: "ملازم أول");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 10,
                column: "NameAr",
                value: "نقيب");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 11,
                column: "NameAr",
                value: "رائد");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 12,
                column: "NameAr",
                value: "مقدم");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 13,
                column: "NameAr",
                value: "عقيد");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 14,
                column: "NameAr",
                value: "عميد");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 15,
                column: "NameAr",
                value: "لواء");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 16,
                column: "NameAr",
                value: "فريق");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 17,
                column: "NameAr",
                value: "فريق أول");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 18,
                column: "NameAr",
                value: "ملازم - طيار");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 19,
                column: "NameAr",
                value: "ملازم أول - طيار");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 20,
                column: "NameAr",
                value: "نقيب - طيار");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 21,
                column: "NameAr",
                value: "رائد - طيار");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 22,
                column: "NameAr",
                value: "مقدم - طيار");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 23,
                column: "NameAr",
                value: "عقيد - طيار");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 24,
                column: "NameAr",
                value: "عميد - طيار");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 25,
                column: "NameAr",
                value: "لواء - طيار");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 26,
                column: "NameAr",
                value: "فريق - طيار");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 27,
                column: "NameAr",
                value: "فريق أول - طيار");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Title",
                schema: "Lkp",
                table: "MilitaryJobTitle",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "جندي" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "جندي أول" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "عريف" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "وكيل رقيب" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "رقيب" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "رقيب أول" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "رئيس رقباء" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "ملازم" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "ملازم أول" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "نقيب" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "رائد" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "مقدم" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "عقيد" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "عميد" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "لواء" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "فريق" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "فريق أول" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "ملازم - طيار" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "ملازم أول - طيار" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "نقيب - طيار" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "رائد - طيار" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "مقدم - طيار" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "عقيد - طيار" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "عميد - طيار" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "لواء - طيار" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "فريق - طيار" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "MilitaryJobTitle",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "NameAr", "Title" },
                values: new object[] { null, "فريق أول - طيار" });
          
        }
    }
}
