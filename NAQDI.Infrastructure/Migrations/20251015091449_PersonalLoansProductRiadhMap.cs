using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class PersonalLoansProductRiadhMap : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "PersonalLoansProduct",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "ترميم المنزل", "Renovation and Home Improvements" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "PersonalLoansProduct",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "شراء سيارة جديدة", "Automobiles Financing" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "PersonalLoansProduct",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "شراء اثاث وسلع معمرة", "Furniture and Consumer Durable Goods" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "PersonalLoansProduct",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مصاريف تعليم", "Educational Finance" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "PersonalLoansProduct",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "رعاية صحية", "Health Care Finance" });

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "PersonalLoansProduct",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 6, 6, true, "سفر وسياحة", "Travel and Tourism Finance" },
                    { 7, 7, true, "دفعة مقدمة للتمويل العقاري", "Down Payment for Mortgage" },
                    { 8, 8, true, "قرض تعليمي", "Education Loan" },
                    { 9, 9, true, "نقل / توحيد الالتزامات", "Balance Transfer Account" },
                    { 10, 10, true, "اعادة جدولة بسبب انخفاض الراتب", "Rescheduling - salary decrease" },
                    { 999, 999, true, "أخرى", "Other" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "PersonalLoansProduct",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "PersonalLoansProduct",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "PersonalLoansProduct",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "PersonalLoansProduct",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "PersonalLoansProduct",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "PersonalLoansProduct",
                keyColumn: "Id",
                keyValue: 999);

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "PersonalLoansProduct",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "تمويل تعليمي", "Education Finance" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "PersonalLoansProduct",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "شراء مديونية", "Loan Buyout" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "PersonalLoansProduct",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "إعادة تمويل", "Refinance" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "PersonalLoansProduct",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "تمويل المتقاعدين", "Retiree financing" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "PersonalLoansProduct",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "أخرى", "Other" });
        }
    }
}
