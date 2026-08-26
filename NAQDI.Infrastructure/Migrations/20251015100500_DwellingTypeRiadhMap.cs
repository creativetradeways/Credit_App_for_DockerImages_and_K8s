using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class DwellingTypeRiadhMap : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "DwellingType",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مالك", "Owned" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "DwellingType",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مستأجر", "Rented" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "DwellingType",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مزود من الشركة", "Company Provided" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "DwellingType",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مع الاهل", "Living with Parents" });

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "DwellingType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[] { 5, 5, true, "أخرى", "Other" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "DwellingType",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "DwellingType",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "ملك", "owned" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "DwellingType",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "ايجار", "rent" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "DwellingType",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مع اخرين", "With others" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "DwellingType",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "سكن من جهة العمل", "Housing from the employer" });
        }
    }
}
