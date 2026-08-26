using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class addedRegionValues : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "City",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ArabicRegion", "EnglishRegion", "NameAr" },
                values: new object[] { "الرياض", "Riyadh", "الرياض" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "City",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ArabicRegion", "EnglishRegion", "NameAr", "NameEn" },
                values: new object[] { "مكة المكرمة", "Makkah", "مكة المكرمة", "MAKKAH" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "City",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ArabicRegion", "EnglishRegion", "NameAr", "NameEn" },
                values: new object[] { "جدة", "Jeddah", "جدة", "JEDDAH" });

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "City",
                columns: new[] { "Id", "ArabicRegion", "Code", "EnglishRegion", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 4, "الطائف", 4, "Taif", true, "الطائف", "TAIF" },
                    { 5, "المدينة المنورة", 5, "Madinah", true, "المدينة المنورة", "MADINAH" },
                    { 6, "الدمام", 6, "Dammam", true, "الدمام", "DAMMAM" },
                    { 7, "الخبر", 7, "Khobar", true, "الخبر", "KHOBAR" },
                    { 8, "الأحساء", 8, "Al-Ahsa", true, "الأحساء", "AL-AHSA" },
                    { 9, "القصيم", 9, "Al-Qassim", true, "القصيم", "AL-QASSIM" },
                    { 10, "حائل", 10, "Hail", true, "حائل", "HAIL" },
                    { 11, "تبوك", 11, "Tabuk", true, "تبوك", "TABUK" },
                    { 12, "أبها", 12, "Abha", true, "أبها", "ABHA" },
                    { 13, "جازان", 13, "Jazan", true, "جازان", "JAZAN" },
                    { 14, "نجران", 14, "Najran", true, "نجران", "NAJRAN" },
                    { 15, "الباحة", 15, "Al-Baha", true, "الباحة", "AL-BAHA" },
                    { 16, "الجوف", 16, "Al-Jouf", true, "الجوف", "AL-JOUF" },
                    { 17, "عرعر", 17, "Arar", true, "عرعر", "ARAR" },
                    { 18, "أخرى", 18, "Other", true, "أخرى", "OTHER" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "City",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "City",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "City",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "City",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "City",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "City",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "City",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "City",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "City",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "City",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "City",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "City",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "City",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "City",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "City",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "City",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ArabicRegion", "EnglishRegion", "NameAr" },
                values: new object[] { "منطقة الرياض", "RIYADH REGION", "الرياض " });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "City",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ArabicRegion", "EnglishRegion", "NameAr", "NameEn" },
                values: new object[] { "منطقة مكة المكرمة", "MAKKAH REGION ", "جدة", "JEDDAH" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "City",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ArabicRegion", "EnglishRegion", "NameAr", "NameEn" },
                values: new object[] { "منطقة مكة المكرمة", "MAKKAH REGION", "مكه", "MAKKAH" });
        }
    }
}
