using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.AutoLeasing.Infrastructure.Migrations
{
    public partial class addnewLookupsData2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "VehicleSpecificationCode",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "جهاز إنذار ضد السرقة", "Anti-Theft Alarm" },
                    { 2, 2, true, "طفاية الحريق", "Fire Extinguisher" },
                    { 3, 3, true, "نظام مكابح مانع للإنزلاق", "Anti-Lock Brake System" },
                    { 4, 4, true, "نظام مكابح أتوماتيكي )لمنع من وقوع الاصطدام الوشيك او الحد من آثاره (", "Auto Braking System" },
                    { 5, 5, true, "مثبت السرعة", "Cruise Control" },
                    { 6, 6, true, "مثبت السرعة التكيفي", "Adaptive Cruise Control" },
                    { 7, 7, true, "حساسات خلفية", "Rear Sensors" },
                    { 8, 8, true, "حساسات أمامية", "Front Sensors" },
                    { 9, 9, true, "كاميرا خلفية", "Rear Camera" },
                    { 10, 10, true, "كاميرا أمامية", "Front Camera" },
                    { 11, 11, true, "كاميرا ذات 360 درجة", "360 Camera" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "VehicleSpecificationCode",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "VehicleSpecificationCode",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "VehicleSpecificationCode",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "VehicleSpecificationCode",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "VehicleSpecificationCode",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "VehicleSpecificationCode",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "VehicleSpecificationCode",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "VehicleSpecificationCode",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "VehicleSpecificationCode",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "VehicleSpecificationCode",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "VehicleSpecificationCode",
                keyColumn: "Id",
                keyValue: 11);
        }
    }
}
