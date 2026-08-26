using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class updateSuppliersMakersModels : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 346);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 371);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 621);

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 533,
                column: "NameAr",
                value: "إتش 6 HEV");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 552,
                column: "NameAr",
                value: "كورفيت Z06");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 553,
                column: "NameAr",
                value: "كورفيت ZR1");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 554,
                column: "NameAr",
                value: "كورفيت E-Ray");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 742,
                column: "NameAr",
                value: "أكاديا AT4X");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 743,
                column: "NameAr",
                value: "أكاديا دينالي");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 745,
                column: "NameAr",
                value: "تيرين AT4X");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 746,
                column: "NameAr",
                value: "تيرين دينالي");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 748,
                column: "NameAr",
                value: "يوكن XL");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 749,
                column: "NameAr",
                value: "يوكن AT4X");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 750,
                column: "NameAr",
                value: "يوكن AT4 ألتيميت");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 751,
                column: "NameAr",
                value: "يوكن دينالي");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 752,
                column: "NameAr",
                value: "سييرا LD");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 753,
                column: "NameAr",
                value: "سييرا HD");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 754,
                column: "NameAr",
                value: "سييرا AT4X");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 755,
                column: "NameAr",
                value: "سييرا دينالي LD");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 756,
                column: "NameAr",
                value: "سييرا دينالي HD");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 757,
                column: "NameAr",
                value: "كانيون AT4X");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 533,
                column: "NameAr",
                value: "إتش 6");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 552,
                column: "NameAr",
                value: "كورفيت");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 553,
                column: "NameAr",
                value: "كورفيت");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 554,
                column: "NameAr",
                value: "كورفيت");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 742,
                column: "NameAr",
                value: "أكاديا");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 743,
                column: "NameAr",
                value: "أكاديا");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 745,
                column: "NameAr",
                value: "تيرين");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 746,
                column: "NameAr",
                value: "تيرين");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 748,
                column: "NameAr",
                value: "يوكن");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 749,
                column: "NameAr",
                value: "يوكن");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 750,
                column: "NameAr",
                value: "يوكن");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 751,
                column: "NameAr",
                value: "يوكن");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 752,
                column: "NameAr",
                value: "سييرا");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 753,
                column: "NameAr",
                value: "سييرا");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 754,
                column: "NameAr",
                value: "سييرا");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 755,
                column: "NameAr",
                value: "سييرا");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 756,
                column: "NameAr",
                value: "سييرا");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 757,
                column: "NameAr",
                value: "كانيون");

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[,]
                {
                    { 346, 346, true, "كيو 5", "Q5", 38 },
                    { 371, 371, true, "تيغوان", "Tiguan", 39 },
                    { 621, 621, true, "إكس", "X", 93 }
                });
        }
    }
}
