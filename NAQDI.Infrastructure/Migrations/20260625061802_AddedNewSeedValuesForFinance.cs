using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class AddedNewSeedValuesForFinance : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "PersonalLoansProduct",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "JobSector",
                columns: new[] { "Id", "Code", "IsActive", "IsGovernment", "IsMuqeem", "IsSaudi", "NameAr", "NameEn" },
                values: new object[] { 6, 6, true, false, false, false, "صاحب عمل خاص", "Self-employed Own Business" });

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "JobSector",
                columns: new[] { "Id", "Code", "IsActive", "IsGovernment", "IsMuqeem", "IsSaudi", "NameAr", "NameEn" },
                values: new object[] { 7, 7, true, false, false, false, "مهني مستقل", "Self-employed Professional" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "PersonalLoansProduct",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "تمويل تعليمي");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "PersonalLoansProduct",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "مصاريف تعليم");

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "PersonalLoansProduct",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[] { 8, 8, true, "قرض تعليمي", "Education Loan" });
        }
    }
}
