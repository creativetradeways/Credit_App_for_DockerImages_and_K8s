using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.AutoLeasing.Infrastructure.Migrations
{
    public partial class addnewLookupsData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Mileage",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "أقل من 50000 )كيلومتر (", "Less than 50,000 KM" },
                    { 2, 2, true, "من 50000 إلى 100000 )كيلومتر (", "50,000 - 100,000 KM" },
                    { 3, 3, true, "أكثر من 100000 )كيلومتر (", "More than 100,000 KM" }
                });

            migrationBuilder.InsertData(
                table: "TransmissionType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "يدوي", "Manual" },
                    { 2, 2, true, "أوتوماتيك", "Automatic" }
                });

            migrationBuilder.InsertData(
                table: "VehicleBodyType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "دراجة نارية 2 دولاب", "VehicleBodyType" },
                    { 2, 2, true, "دراجة نارية 3 دولاب", "Motorcycle 3 Wheels" },
                    { 3, 3, true, "دراجة نارية 4 دولاب", "Motorcycle 4 Wheels" },
                    { 4, 4, true, "سيارة صغيرة 2 باب", "Small Car 2 Doors" },
                    { 5, 5, true, "سيارة صغيرة 4 باب", "Small Car 4 Doors" },
                    { 6, 6, true, "سيارة صالون", "" },
                    { 7, 7, true, "سيارة مكشوفة 2 باب", "Open-Air Car 2 Doors" },
                    { 8, 8, true, "سيارة مكشوفة 4 باب", "Open-Air Car 3 Doors" },
                    { 9, 9, true, "سيارة طوارئ", "Emergency Car" },
                    { 10, 10, true, "سيارة سياحة", "Tourism Car" },
                    { 11, 11, true, "سيارة رياضية", "Sport Car" },
                    { 12, 12, true, "شاحنة أقل من 3500 كج", "Truck Less Than 3500 KG" },
                    { 13, 13, true, "شاحنة", "Truck" },
                    { 14, 14, true, "صهريج (وايت )", "Tank - White" },
                    { 15, 15, true, "قلاب", "Inverter" },
                    { 16, 16, true, "حافلة حتى 21 مقعد", "Bus Up To 12 Benches" },
                    { 17, 17, true, "حافلة فوق 21 مقعد", "Bus Above 12 Benches" },
                    { 18, 18, true, "مقطور ة", "Trailer" },
                    { 19, 19, true, "معدات ثقيلة زراعية", "Agricultural Heavy Equipment" },
                    { 20, 20, true, "معدات للشغال العامة", "Public Works Equipment" },
                    { 21, 21, true, "غيره", "Other" }
                });

            migrationBuilder.InsertData(
                table: "VehicleColor",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "أبيض", "White" },
                    { 2, 2, true, "أسود", "Black" },
                    { 3, 3, true, "أزرق", "Blue" },
                    { 4, 4, true, "أحمر", "Red" },
                    { 5, 5, true, "أخضر", "Green" },
                    { 6, 6, true, "أصفر", "Yellow" },
                    { 7, 7, true, "ذهبي", "Gold" },
                    { 8, 8, true, "فضي", "Silver" },
                    { 9, 9, true, "برتقالي", "Orange" },
                    { 10, 10, true, "وردي", "Pink" },
                    { 11, 11, true, "بني", "Brown" },
                    { 12, 12, true, "بيج", "Beige" },
                    { 13, 13, true, "رمادي", "Gray" },
                    { 14, 14, true, "سماوي", "light Blue" },
                    { 15, 15, true, "أخضر غامق", "Dark Green" },
                    { 16, 16, true, "لولي", "Pearl" }
                });

            migrationBuilder.InsertData(
                table: "VehicleColor",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 17, 17, true, "بنفسجي", "Purple" },
                    { 18, 18, true, "زيتي", "Oliy" },
                    { 19, 19, true, "عنابي", "Burgundy" },
                    { 20, 20, true, "رملي", "Sandy" },
                    { 21, 21, true, "برونزي", "Bronze" },
                    { 22, 22, true, "كحلي", "Dark Blue" },
                    { 23, 23, true, "فستقي", "Pistachio" },
                    { 24, 24, true, "آخر", "Other" }
                });

            migrationBuilder.InsertData(
                table: "VehicleEngineSize",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "حتى 2,000 )سنتمتر مكعب(", "Up To 2,000 CC" },
                    { 2, 2, true, "من 2,000 إلى 4,000 )سنتم رت مكعب (", "2000 CC to 4,000 CC" },
                    { 3, 3, true, "فوق 4,000 )سنتم رت مكعب(", "Above 4,000 CC" }
                });

            migrationBuilder.InsertData(
                table: "VehicleIdType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "الرقم التسلسلى", "Sequence Number" },
                    { 2, 2, true, "البطاقة الجمركية", "Custom Card" }
                });

            migrationBuilder.InsertData(
                table: "VehicleUse",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "شخصي", "Private" },
                    { 2, 2, true, "تجاري", "Commercial" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Mileage",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Mileage",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Mileage",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TransmissionType",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TransmissionType",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "VehicleBodyType",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "VehicleBodyType",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "VehicleBodyType",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "VehicleBodyType",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "VehicleBodyType",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "VehicleBodyType",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "VehicleBodyType",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "VehicleBodyType",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "VehicleBodyType",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "VehicleBodyType",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "VehicleBodyType",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "VehicleBodyType",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "VehicleBodyType",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "VehicleBodyType",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "VehicleBodyType",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "VehicleBodyType",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "VehicleBodyType",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "VehicleBodyType",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "VehicleBodyType",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "VehicleBodyType",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "VehicleBodyType",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "VehicleColor",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "VehicleEngineSize",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "VehicleEngineSize",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "VehicleEngineSize",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "VehicleIdType",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "VehicleIdType",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "VehicleUse",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "VehicleUse",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
