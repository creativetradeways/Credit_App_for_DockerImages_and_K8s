using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class SocialStatusRiadhMap : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "SocialStatus",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "SocialStatus",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "SocialStatus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "اعزب", "Single" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "SocialStatus",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameEn",
                value: "Married");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "SocialStatus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مطلق", "Divorced" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "SocialStatus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "ارمل ", "Widowed" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "SocialStatus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "منفصل", "Separated" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "SocialStatus",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "اعزب ", "Single Male" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "SocialStatus",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameEn",
                value: "Married Male ");

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "SocialStatus",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { " غير متزوجة", "Single Female" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "SocialStatus",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "متزوجة ", "Married Female" });

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "SocialStatus",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "مطلقة", "Divorced Female" });

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "SocialStatus",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 6, 6, true, "ارمله", "Widowed Female" },
                    { 7, 7, true, "اخرى", "Other" }
                });
        }
    }
}
