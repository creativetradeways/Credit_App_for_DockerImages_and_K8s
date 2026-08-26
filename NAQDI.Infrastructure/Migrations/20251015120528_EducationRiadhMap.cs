using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class EducationRiadhMap : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "Education",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Code", "NameAr", "NameEn" },
                values: new object[] { 10, "اقل من الثانوية", "Not a high school graduate" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "Education",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "NameAr", "NameEn" },
                values: new object[] { 12, "خريج مدرسة ثانوية", "High School" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "Education",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "NameAr", "NameEn" },
                values: new object[] { 14, "14 سنة - درجة معادلة", "14 years. Associate Degree" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "Education",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "NameAr", "NameEn" },
                values: new object[] { 18, "درجة الماجيستير", "Masters Degree" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "Education",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "NameAr", "NameEn" },
                values: new object[] { 20, "درجة الدكتوراه", "Doctorate" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "Education",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Code", "NameAr", "NameEn" },
                values: new object[] { 1, "لا يوجد", "None" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "Education",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "NameAr", "NameEn" },
                values: new object[] { 2, "لا يوجد", "Primary" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "Education",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "NameAr", "NameEn" },
                values: new object[] { 3, "لا يوجد", "Secondary" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "Education",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "NameAr", "NameEn" },
                values: new object[] { 4, "لا يوجد", "Academic" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "Education",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "NameAr", "NameEn" },
                values: new object[] { 5, "لا يوجد", "High Education" });
        }
    }
}
