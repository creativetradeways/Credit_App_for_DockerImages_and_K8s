using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class UpdateVehSuppliersMakersModels : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_CalculatorSettings_ClientIdType_ClientTypeId",
            //    schema: "Prv",
            //    table: "CalculatorSettings");

            //migrationBuilder.AlterColumn<int>(
            //    name: "ClientTypeId",
            //    schema: "Prv",
            //    table: "CalculatorSettings",
            //    type: "int",
            //    nullable: true,
            //    oldClrType: typeof(int),
            //    oldType: "int");

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NameAr", "NameEn", "VehicleSupplierId" },
                values: new object[] { "تويوتا", "Toyota", 2 });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NameAr", "NameEn", "VehicleSupplierId" },
                values: new object[] { "لكزس", "Lexus", 2 });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleSupplierId" },
                values: new object[,]
                {
                    { 49, 49, true, "هوندا", "Honda", 1 },
                    { 51, 51, true, "ميتسوبيشي", "Mitsubishi", 3 },
                    { 72, 72, true, "بايك", "BAIC", 4 },
                    { 74, 74, true, "بي واي دي", "BYD", 5 },
                    { 75, 75, true, "فورد", "Ford", 6 },
                    { 76, 76, true, "لينكولن", "Lincoln", 6 },
                    { 77, 77, true, "كايي", "Kaiyi", 4 }
                });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "فورتشنر", "Fortuner" });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "هايس", "Hiace" });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "هايلكس غمارتين", "Hilux Double Cab" });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "إنوفا", "Innova" });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "لاندكروزر بيك أب", "Land Cruiser Pickup" });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[] { 6, "ال سي 300", "Land Cruiser 300", 1 });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[] { 7, "برادو", "Prado", 1 });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[] { 8, "راف فور", "RAV4", 1 });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Code", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[] { 9, "يارس", "Yaris", 1 });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Code", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[] { 10, "راش", "Rush", 1 });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Code", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[] { 11, "لاند كروزر 70", "Land Cruiser 70", 1 });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Code", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[] { 12, "سوبرا", "Supra", 1 });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Code", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[] { 13, "هايلاندر", "Highlander", 1 });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Code", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[] { 14, "جي آر 86", "GR86", 1 });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Code", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[] { 15, "كامري", "Camry", 1 });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[,]
                {
                    { 16, 16, true, "كورولا", "Corolla", 1 },
                    { 17, 17, true, "كراون", "Crown", 1 },
                    { 18, 18, true, "كورولا كروس", "Corolla Cross", 1 },
                    { 19, 19, true, "رايز", "Raize", 1 },
                    { 20, 20, true, "هايلكس غمارة واحدة", "Hilux Single Cab", 1 },
                    { 21, 21, true, "فيلوز", "Veloz", 1 },
                    { 22, 22, true, "أوربان كروزر", "Urban Cruiser", 1 },
                    { 23, 23, true, "لاندكروزر هارد توب", "Land Cruiser Hardtop", 1 },
                    { 24, 24, true, "لاند كروزر", "Land Cruiser", 1 },
                    { 42, 42, true, "كونا", "Kona", 3 },
                    { 43, 43, true, "فينيو", "Venue", 3 },
                    { 44, 44, true, "باليسايد", "Palisade", 3 },
                    { 45, 45, true, "اكسنت", "Accent", 3 },
                    { 46, 46, true, "أزيرا", "Azera", 3 },
                    { 47, 47, true, "إلنترا", "Elantra", 3 },
                    { 48, 48, true, "سنتافي", "Santa Fe", 3 },
                    { 49, 49, true, "سوناتا", "Sonata", 3 },
                    { 50, 50, true, "توسان", "Tucson", 3 }
                });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[,]
                {
                    { 51, 51, true, "فيلوستر", "Veloster", 3 },
                    { 52, 52, true, "كريتا", "Creta", 3 },
                    { 53, 53, true, "كريتا جراند", "Grand Creta", 3 },
                    { 54, 54, true, "جراند i10", "Grand i10", 3 },
                    { 55, 55, true, "ستارجيزر", "Stargazer", 3 },
                    { 56, 56, true, "ايونيك 5", "Ioniq 5", 3 },
                    { 57, 57, true, "ايونيك 6", "Ioniq 6", 3 },
                    { 58, 58, true, "يو إكس", "UX", 2 },
                    { 59, 59, true, "إي إس", "ES", 2 },
                    { 60, 60, true, "إل إس", "LS", 2 },
                    { 61, 61, true, "إل إكس", "LX", 2 },
                    { 62, 62, true, "إن إكس", "NX", 2 },
                    { 63, 63, true, "آر سي إف", "RC-F", 2 },
                    { 64, 64, true, "آر إكس", "RX", 2 },
                    { 65, 65, true, "إل سي", "LC", 2 },
                    { 66, 66, true, "آي إس", "IS", 2 }
                });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "عبدالله هاشم", "Abdullah Hashim" });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "عبداللطيف جميل", "Abdul Latif Jameel" });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "العيسائي", "Alesayi" });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "الأهلية", "Al Ahliya" });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "الفطيم", "Al Futtaim" });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "توكيلات الجزيرة", "Al Jazirah Vehicles" });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 7, 7, true, "الجبر", "Al Jabr" },
                    { 9, 9, true, "الجميح", "Aljomaih" },
                    { 10, 10, true, "المجدوعي", "Almajdouie" },
                    { 11, 11, true, "الشاعر", "Al Shaer" },
                    { 12, 12, true, "الوعلان", "Al Wallan" },
                    { 14, 14, true, "تقنية السيارات السريعة", "Fast Automotive Technology" },
                    { 15, 15, true, "الحاج حسين علي رضا", "Alhaj Hussein Ali Reda" },
                    { 16, 16, true, "جياد الحديثة", "Jiad Modern" },
                    { 17, 17, true, "الجفالي", "Juffali" },
                    { 18, 18, true, "لوسد", "Lucid KSA" },
                    { 19, 19, true, "محمد يوسف ناغي", "Mohamed Yousuf Naghi" },
                    { 20, 20, true, "نجيب أوتو", "Najeeb Auto" },
                    { 21, 21, true, "نحو الشرق", "Nahw Al Sharq" },
                    { 22, 22, true, "التوريدات الوطنية", "National Supplies" },
                    { 23, 23, true, "بترومين", "Petromin" },
                    { 25, 25, true, "ساماكو", "SAMACO" },
                    { 26, 26, true, "سنابل الحديثة", "Sanabel Modern" },
                    { 27, 27, true, "تأجير", "Taajeer" },
                    { 28, 28, true, "التوكيلات العالمية", "Universal Motors Agencies" },
                    { 29, 29, true, "المتحدة", "United" }
                });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 30, 30, true, "توزيع وتسويق السيارات", "Vehicle Distribution and Marketing" },
                    { 32, 32, true, "اليمني", "Yemeni" },
                    { 35, 35, true, "عبدالله صالح البازعي للسيارات", "Abdullah Saleh Al-Bazai Automotive" },
                    { 36, 36, true, "بوابة العربات", "Car Gateway" },
                    { 38, 38, true, "الكترومين", "Electromin" },
                    { 39, 39, true, "الليث اللامع", "Al-Layth Al-Lamea" },
                    { 40, 40, true, "شدوان الدولية", "Shadwan International" },
                    { 41, 41, true, "تسلا", "Tesla" },
                    { 42, 42, true, "سير الشرق", "Serre Al-Sharq" }
                });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NameAr", "NameEn", "VehicleSupplierId" },
                values: new object[] { "هيونداي", "Hyundai", 12 });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleSupplierId" },
                values: new object[,]
                {
                    { 4, 4, true, "جيلي", "Geely", 12 },
                    { 5, 5, true, "رينو", "Renault", 12 },
                    { 6, 6, true, "جينيسيس", "Genesis", 12 },
                    { 7, 7, true, "هيونداي", "Hyundai", 10 },
                    { 8, 8, true, "جينيسيس", "Genesis", 10 },
                    { 9, 9, true, "شانجان", "Changan", 10 },
                    { 10, 10, true, "بيجو", "Peugeot", 10 },
                    { 11, 11, true, "سيتروين", "Citroen", 10 },
                    { 12, 12, true, "بي إم دبليو", "BMW", 19 },
                    { 13, 13, true, "ميني", "MINI", 19 },
                    { 14, 14, true, "رولز رويس", "Rolls-Royce", 19 },
                    { 15, 15, true, "فورد", "Ford", 19 },
                    { 16, 16, true, "لينكولن", "Lincoln", 19 },
                    { 17, 17, true, "جاغوار", "Jaguar", 19 },
                    { 18, 18, true, "لاند روفر", "Land Rover", 19 },
                    { 21, 21, true, "كيا", "Kia", 7 },
                    { 22, 22, true, "لينك اند كو", "Lynk & Co", 7 },
                    { 23, 23, true, "جيه ام سي", "JMC", 7 },
                    { 24, 24, true, "نيسان", "Nissan", 23 },
                    { 25, 25, true, "إنفينيتي", "Infiniti", 23 },
                    { 26, 26, true, "فيات", "Fiat", 23 },
                    { 27, 27, true, "ألفا روميو", "Alfa Romeo", 23 },
                    { 28, 28, true, "أبارث", "Abarth", 23 },
                    { 29, 29, true, "شفروليه", "Chevrolet", 28 },
                    { 32, 32, true, "هونشي", "Hongqi", 28 },
                    { 33, 33, true, "دونغ فينغ", "Dongfeng", 28 },
                    { 35, 35, true, "جي إم سي", "GMC", 9 },
                    { 36, 36, true, "كاديلاك", "Cadillac", 9 },
                    { 37, 37, true, "جي إيه سي", "GAC", 9 },
                    { 38, 38, true, "أودي", "Audi", 25 },
                    { 39, 39, true, "فولكس واجن", "Volkswagen", 25 },
                    { 40, 40, true, "بورش", "Porsche", 25 },
                    { 41, 41, true, "بنتلي", "Bentley", 25 },
                    { 42, 42, true, "لامبورغيني", "Lamborghini", 25 },
                    { 43, 43, true, "سكودا", "Skoda", 25 },
                    { 44, 44, true, "مرسيدس", "Mercedes-Benz", 17 },
                    { 45, 45, true, "دودج", "Dodge", 29 },
                    { 46, 46, true, "جيب", "Jeep", 29 },
                    { 47, 47, true, "كرايسلر", "Chrysler", 29 },
                    { 48, 48, true, "رام", "RAM", 29 },
                    { 52, 52, true, "شيري", "Chery", 26 }
                });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleSupplierId" },
                values: new object[,]
                {
                    { 53, 53, true, "إكسيد", "Exeed", 26 },
                    { 54, 54, true, "أومودا", "Omoda", 26 },
                    { 55, 55, true, "جايكو", "Jaecoo", 26 },
                    { 56, 56, true, "ام جي", "MG", 16 },
                    { 58, 58, true, "بيستون", "Bestune", 27 },
                    { 59, 59, true, "جيتور", "Jetour", 22 },
                    { 60, 60, true, "هافال", "Haval", 30 },
                    { 61, 61, true, "جريت وول", "Great Wall", 30 },
                    { 62, 62, true, "تانك", "Tank", 30 },
                    { 63, 63, true, "سوبارو", "Subaru", 32 },
                    { 64, 64, true, "ايسوزو", "Isuzu", 32 },
                    { 65, 65, true, "سوزوكي", "Suzuki", 20 },
                    { 66, 66, true, "مازدا", "Mazda", 15 },
                    { 67, 67, true, "لوسد", "Lucid", 18 },
                    { 68, 68, true, "مكلارين", "McLaren", 21 },
                    { 70, 70, true, "فيراري", "Ferrari", 14 },
                    { 73, 73, true, "ليفان", "Livan", 11 },
                    { 78, 78, true, "مازيراتي", "Maserati", 28 },
                    { 79, 79, true, "كي جي إم", "KGM", 35 },
                    { 80, 80, true, "ماكسوس", "Maxus", 36 },
                    { 81, 81, true, "آي كاور", "iCAUR", 36 },
                    { 82, 82, true, "فوتون", "Foton", 23 },
                    { 83, 83, true, "استون مارتن", "Aston Martin", 15 },
                    { 85, 85, true, "فولفو", "Volvo", 38 },
                    { 86, 86, true, "لوتوس", "Lotus", 12 },
                    { 87, 87, true, "زيكر", "Zeekr", 12 },
                    { 88, 88, true, "جاك", "JAC", 39 },
                    { 89, 89, true, "روكس", "Rox", 39 },
                    { 90, 90, true, "هامر", "Hummer", 9 },
                    { 91, 91, true, "زوتي", "Zotye", 40 },
                    { 92, 92, true, "سوإيست", "Soueast", 42 },
                    { 93, 93, true, "تسلا", "Tesla", 41 },
                    { 94, 94, true, "جيب", "Jeep", 23 },
                    { 95, 95, true, "كرايسلر", "Chrysler", 23 },
                    { 96, 96, true, "رام", "RAM", 23 },
                    { 97, 97, true, "دودج", "Dodge", 23 }
                });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[,]
                {
                    { 88, 88, true, "اكليبس كروس", "Eclipse Cross", 51 },
                    { 89, 89, true, "مونتيرو سبورت", "Montero Sport", 51 },
                    { 90, 90, true, "إيه إس إكس", "ASX", 51 },
                    { 91, 91, true, "إل 200", "L200", 51 },
                    { 92, 92, true, "اوتلاندر", "Outlander", 51 },
                    { 93, 93, true, "إكسباندر", "Xpander", 51 }
                });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[,]
                {
                    { 94, 94, true, "إكسباندر كروس", "Xpander Cross", 51 },
                    { 141, 141, true, "إتش آر في", "HR-V", 49 },
                    { 142, 142, true, "أكورد", "Accord", 49 },
                    { 143, 143, true, "سيتي", "City", 49 },
                    { 144, 144, true, "سيفيك", "Civic", 49 },
                    { 145, 145, true, "سي آر في", "CR-V", 49 },
                    { 146, 146, true, "أوديسي", "Odyssey", 49 },
                    { 147, 147, true, "بايلوت", "Pilot", 49 },
                    { 148, 148, true, "زد آر في", "ZR-V", 49 },
                    { 149, 149, true, "سيفيك تايب آر", "Civic Type R", 49 },
                    { 150, 150, true, "أكورد هايبرد", "Accord Hybrid", 49 },
                    { 398, 398, true, "بي جي 80", "BJ80", 72 },
                    { 399, 399, true, "بي جي 40 إف", "BJ40 F", 72 },
                    { 400, 400, true, "بي جي 40 إس إي", "BJ40 SE", 72 },
                    { 401, 401, true, "بي جي 30", "BJ30", 72 },
                    { 402, 402, true, "بي جي 40 إس أوف رود", "BJ40 S Off-Road", 72 },
                    { 403, 403, true, "دي 50", "D50", 72 },
                    { 404, 404, true, "إكس 35 4 إيه تي لكجري", "X35 4AT Luxury", 72 },
                    { 405, 405, true, "إكس 35 إليت سي في تي", "X35 Elite CVT", 72 },
                    { 406, 406, true, "إكس 35 سي في تي لكجري", "X35 CVT Luxury", 72 },
                    { 407, 407, true, "إكس 55 تيربو إل في 2", "X55 Turbo LV2", 72 },
                    { 408, 408, true, "إكس 55 تيربو إل في 3", "X55 Turbo LV3", 72 },
                    { 409, 409, true, "إكس 55 تيربو إل في 4", "X55 Turbo LV4", 72 },
                    { 410, 410, true, "بايك يو 5 بلس لكجري سي في تي", "BAIC U5 Plus Luxury CVT", 72 },
                    { 411, 411, true, "بايك يو 5 بلس لكجري سي في تي إس آر", "BAIC U5 Plus Luxury CVT SR", 72 },
                    { 412, 412, true, "بايك يو 5 بلس هونر سي في تي", "BAIC U5 Plus Honor CVT", 72 },
                    { 413, 413, true, "بي جي 40 سي تيربو 8 إيه تي هونر", "BJ40 C Turbo 8AT Honor", 72 },
                    { 414, 414, true, "بي جي 40 سي إكزكلوسيف", "BJ40 C Exclusive", 72 },
                    { 415, 415, true, "بي جي 40 تشامبيون 2.3 تي", "BJ40 Champion 2.3T", 72 },
                    { 416, 416, true, "بي جي 40 تشامبيون تيربو 8 إيه تي", "BJ40 Champion Turbo 8AT", 72 },
                    { 417, 417, true, "بي جي 60 فلاجشيب", "BJ60 Flagship", 72 },
                    { 418, 418, true, "بي جي 60 إليت", "BJ60 Elite", 72 },
                    { 419, 419, true, "إكس 7 أونور", "X7 Honor", 72 },
                    { 420, 420, true, "إكس 7 لكجري", "X7 Luxury", 72 },
                    { 421, 421, true, "إكس 7 إليت", "X7 Elite", 72 },
                    { 422, 422, true, "إكس 7 كومفورت", "X7 Comfort", 72 },
                    { 423, 423, true, "إكس 7 إكزكلوسيف", "X7 Exclusive", 72 },
                    { 424, 424, true, "إكس 7 إكزكلوسيف تيربو", "X7 Exclusive Turbo", 72 },
                    { 425, 425, true, "إكس 7 فلاجشيب تيربو", "X7 Flagship Turbo", 72 },
                    { 426, 426, true, "إكس 7 فلاجشيب", "X7 Flagship", 72 },
                    { 427, 427, true, "سيلايون 5", "BYD SEALION 5", 74 },
                    { 428, 428, true, "اتو 8", "BYD ATTO 8", 74 }
                });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[,]
                {
                    { 429, 429, true, "سونغ بلس", "BYD SONG PLUS", 74 },
                    { 430, 430, true, "شارك 6", "BYD SHARK 6", 74 },
                    { 431, 431, true, "سيل 7", "BYD SEAL 7", 74 },
                    { 432, 432, true, "تشين بلس", "BYD QIN PLUS", 74 },
                    { 433, 433, true, "سيلايون 7", "BYD SEALION 7", 74 },
                    { 434, 434, true, "سيل", "BYD SEAL", 74 },
                    { 435, 435, true, "اتو 3", "BYD ATTO 3", 74 },
                    { 521, 521, true, "إكس 3", "X3", 77 },
                    { 522, 522, true, "إكس 3 برو", "X3 PRO", 77 },
                    { 523, 523, true, "إي 5", "E5", 77 },
                    { 524, 524, true, "إكس 7", "X7", 77 },
                    { 782, 782, true, "اكسبيديشن", "Expedition", 75 },
                    { 783, 783, true, "اكسبلورر", "Explorer", 75 },
                    { 784, 784, true, "موستانج", "Mustang", 75 },
                    { 785, 785, true, "رنجر", "Ranger", 75 },
                    { 786, 786, true, "توروس", "Taurus", 75 },
                    { 787, 787, true, "اف 150", "F-150", 75 },
                    { 788, 788, true, "اف 150 رابتور", "F-150 Raptor", 75 },
                    { 789, 789, true, "برونكو", "Bronco", 75 },
                    { 790, 790, true, "تيريتوري", "Territory", 75 },
                    { 791, 791, true, "ايفرست", "Everest", 75 },
                    { 792, 792, true, "برونكو رابتر", "Bronco Raptor", 75 },
                    { 793, 793, true, "رنجر رابتر", "Ranger Raptor", 75 },
                    { 794, 794, true, "كورسير", "Corsair", 76 },
                    { 795, 795, true, "نوتيلوس", "Nautilus", 76 },
                    { 796, 796, true, "أفياتور", "Aviator", 76 },
                    { 797, 797, true, "نافيجيتور", "Navigator", 76 }
                });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[,]
                {
                    { 25, 25, true, "تيلورايد", "Telluride", 21 },
                    { 26, 26, true, "بيجاس", "Pegas", 21 },
                    { 27, 27, true, "سيلتوس", "Seltos", 21 },
                    { 28, 28, true, "كي 5", "K5", 21 },
                    { 29, 29, true, "سبورتاج", "Sportage", 21 },
                    { 30, 30, true, "كي 8 آي سي إي", "K8 ICE", 21 },
                    { 31, 31, true, "سورينتو", "Sorento", 21 },
                    { 32, 32, true, "كارينز", "Carens", 21 },
                    { 33, 33, true, "سونيت", "Sonet", 21 },
                    { 34, 34, true, "كي 8 إتش إي في", "K8 HEV", 21 },
                    { 35, 35, true, "كي 3", "K3", 21 },
                    { 36, 36, true, "سبورتاج إل", "Sportage L", 21 },
                    { 37, 37, true, "كي 4", "K4", 21 },
                    { 38, 38, true, "إي في 5", "EV5", 21 },
                    { 39, 39, true, "إي في 9", "EV9", 21 },
                    { 40, 40, true, "تاسمان", "Tasman", 21 },
                    { 41, 41, true, "كرنفال هايبرد", "Carnival Hybrid", 21 },
                    { 67, 67, true, "اكسبيديشن", "Expedition", 15 },
                    { 68, 68, true, "اكسبلورر", "Explorer", 15 },
                    { 69, 69, true, "موستانج", "Mustang", 15 },
                    { 70, 70, true, "رنجر", "Ranger", 15 },
                    { 71, 71, true, "توروس", "Taurus", 15 },
                    { 72, 72, true, "اف 150", "F-150", 15 },
                    { 73, 73, true, "اف 150 رابتور", "F-150 Raptor", 15 },
                    { 74, 74, true, "برونكو", "Bronco", 15 },
                    { 75, 75, true, "تيريتوري", "Territory", 15 },
                    { 76, 76, true, "ايفرست", "Everest", 15 },
                    { 77, 77, true, "برونكو رابتر", "Bronco Raptor", 15 },
                    { 78, 78, true, "رنجر رابتر", "Ranger Raptor", 15 },
                    { 79, 79, true, "كورسير", "Corsair", 16 },
                    { 80, 80, true, "نوتيلوس", "Nautilus", 16 },
                    { 81, 81, true, "أفياتور", "Aviator", 16 },
                    { 82, 82, true, "نافيجيتور", "Navigator", 16 },
                    { 83, 83, true, "5008", "5008", 10 },
                    { 84, 84, true, "3008", "3008", 10 },
                    { 85, 85, true, "2008", "2008", 10 },
                    { 86, 86, true, "408", "408", 10 },
                    { 87, 87, true, "لاند تريك", "Landtrek", 10 },
                    { 95, 95, true, "كول راي", "Coolray", 4 },
                    { 96, 96, true, "إمجراند", "Emgrand", 4 },
                    { 97, 97, true, "ازكارا", "Azkarra", 4 },
                    { 98, 98, true, "توجيلا", "Tugella", 4 }
                });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[,]
                {
                    { 99, 99, true, "اوكافانجو", "Okavango", 4 },
                    { 100, 100, true, "مونجارو", "Monjaro", 4 },
                    { 101, 101, true, "جيومتري سي", "Geometry C", 4 },
                    { 102, 102, true, "ستار راي", "Starray", 4 },
                    { 103, 103, true, "بريفيس", "Preface", 4 },
                    { 104, 104, true, "جي إكس 3 برو", "GX3 Pro", 4 },
                    { 105, 105, true, "سيتي راي", "Cityray", 4 },
                    { 106, 106, true, "اكستيرا", "X-Terra", 24 },
                    { 107, 107, true, "كيكس", "Kicks", 24 },
                    { 108, 108, true, "التيما", "Altima", 24 },
                    { 109, 109, true, "ماكسيما", "Maxima", 24 },
                    { 110, 110, true, "باثفايندر", "Pathfinder", 24 },
                    { 111, 111, true, "باترول", "Patrol", 24 },
                    { 112, 112, true, "صني", "Sunny", 24 },
                    { 113, 113, true, "إكس-تريل", "X-Trail", 24 },
                    { 114, 114, true, "زد", "Z", 24 },
                    { 115, 115, true, "ماجنايت", "Magnite", 24 },
                    { 116, 116, true, "باترول برو -4 اكس", "Patrol PRO-4X", 24 },
                    { 117, 117, true, "باترول نيسمو", "Patrol Nismo", 24 },
                    { 118, 118, true, "آر إكس 5", "RX5", 56 },
                    { 119, 119, true, "زد إس", "ZS", 56 },
                    { 120, 120, true, "آر إكس 8", "RX8", 56 },
                    { 121, 121, true, "إتش إس", "HS", 56 },
                    { 122, 122, true, "إم جي 3", "MG3", 56 },
                    { 123, 123, true, "إم جي 5", "MG5", 56 },
                    { 124, 124, true, "إم جي 7", "MG7", 56 },
                    { 125, 125, true, "جي تي", "GT", 56 },
                    { 126, 126, true, "ون", "ONE", 56 },
                    { 127, 127, true, "ويل", "WHALE", 56 },
                    { 128, 128, true, "إم جي 4", "MG4", 56 },
                    { 129, 129, true, "آر إكس 9", "RX9", 56 },
                    { 130, 130, true, "سايبرستر", "Cyberster", 56 },
                    { 131, 131, true, "بي 70", "B70", 58 },
                    { 132, 132, true, "تي 77 برو", "T77 Pro", 58 },
                    { 133, 133, true, "بي 70 إس", "B70S", 58 },
                    { 134, 134, true, "تي 90", "T90", 58 },
                    { 135, 135, true, "أو 1", "O1", 22 },
                    { 136, 136, true, "أو 5", "O5", 22 },
                    { 137, 137, true, "أو 3", "O3", 22 },
                    { 138, 138, true, "أو 3 بلس", "O3 Plus", 22 },
                    { 139, 139, true, "أو 9", "O9", 22 },
                    { 140, 140, true, "أو 6", "O6", 22 }
                });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[,]
                {
                    { 151, 151, true, "تيجو 2 برو", "Tiggo 2 Pro", 52 },
                    { 152, 152, true, "أريزو 5", "Arrizo 5", 52 },
                    { 153, 153, true, "تيجو 7 برو", "Tiggo 7 Pro", 52 },
                    { 154, 154, true, "تيجو 8 برو", "Tiggo 8 Pro", 52 },
                    { 155, 155, true, "أريزو 6 برو", "Arrizo 6 Pro", 52 },
                    { 156, 156, true, "تيجو 4 برو", "Tiggo 4 Pro", 52 },
                    { 157, 157, true, "أريزو 5 برو", "Arrizo 5 Pro", 52 },
                    { 158, 158, true, "أريزو 8 برو", "Arrizo 8 Pro", 52 },
                    { 159, 159, true, "تيجو 7 برو ماكس", "Tiggo 7 Pro Max", 52 },
                    { 160, 160, true, "تيجو 8 برو ماكس", "Tiggo 8 Pro Max", 52 },
                    { 161, 161, true, "تيجو 9", "Tiggo 9", 52 },
                    { 162, 162, true, "جي 90", "G90", 6 },
                    { 163, 163, true, "جي 80", "G80", 6 },
                    { 164, 164, true, "جي 70", "G70", 6 },
                    { 165, 165, true, "جي في 80", "GV80", 6 },
                    { 166, 166, true, "جي في 70", "GV70", 6 },
                    { 167, 167, true, "جي في 60", "GV60", 6 },
                    { 168, 168, true, "جي 80 كهربائي", "G80 EV", 6 },
                    { 169, 169, true, "جي 70 كهربائي", "G70 EV", 6 },
                    { 170, 170, true, "إير بيور", "Air Pure", 67 },
                    { 171, 171, true, "إير تورينق", "Air Touring", 67 },
                    { 172, 172, true, "إير جراند تورينق", "Air Grand Touring", 67 },
                    { 173, 173, true, "إير سافاير", "Air Sapphire", 67 },
                    { 174, 174, true, "فيجاس كابينة مزدوجة", "Vegas Double Cab", 23 },
                    { 175, 175, true, "فيجاس كابينة واحدة", "Vegas Single Cab", 23 },
                    { 176, 176, true, "جراند أفينيو", "Grand Avenue", 23 },
                    { 188, 188, true, "تشانجر", "Challenger", 45 },
                    { 189, 189, true, "تشارجر", "Charger", 45 },
                    { 190, 190, true, "دورانجو", "Durango", 45 },
                    { 191, 191, true, "300", "300", 47 },
                    { 192, 192, true, "سي إس 95", "CS95", 9 },
                    { 193, 193, true, "سي إس 85", "CS85", 9 },
                    { 194, 194, true, "سي إس 35 بلس", "CS35 Plus", 9 },
                    { 195, 195, true, "ألسفن", "Alsvin", 9 },
                    { 196, 196, true, "هنتر", "Hunter", 9 },
                    { 197, 197, true, "إيدو بلس", "Eado Plus", 9 },
                    { 198, 198, true, "سي إس 75 بلس", "CS75 Plus", 9 },
                    { 199, 199, true, "يوني كي", "UNI-K", 9 },
                    { 200, 200, true, "يوني تي", "UNI-T", 9 },
                    { 201, 201, true, "يوني في", "UNI-V", 9 },
                    { 202, 202, true, "يوني إس", "UNI-S", 9 },
                    { 203, 203, true, "رانجلر", "Wrangler", 46 }
                });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[,]
                {
                    { 204, 204, true, "رانجلر 85", "Wrangler 85", 46 },
                    { 205, 205, true, "رانجلر روك سلايد", "Wrangler Rock Slide", 46 },
                    { 206, 206, true, "رانجلر مواب 392", "Wrangler Moab 392", 46 },
                    { 207, 207, true, "رانجلر وايت كاب", "Wrangler White Cap", 46 },
                    { 208, 208, true, "رانجلر ويليز 392", "Wrangler Willys 392", 46 },
                    { 209, 209, true, "جراند شيروكي", "Grand Cherokee", 46 },
                    { 210, 210, true, "جلاديتور", "Gladiator", 46 },
                    { 211, 211, true, "جراند واجونير", "Grand Wagoneer", 46 },
                    { 212, 212, true, "كوماندر", "Commander", 46 },
                    { 213, 213, true, "في إكس", "VX", 53 },
                    { 214, 214, true, "تي إكس إل", "TXL", 53 },
                    { 215, 215, true, "إل إكس", "LX", 53 },
                    { 216, 216, true, "آر إكس", "RX", 53 },
                    { 217, 217, true, "إي إس", "ES", 53 },
                    { 218, 218, true, "إي تي", "ET", 53 },
                    { 219, 219, true, "إكس 70", "X70", 59 },
                    { 220, 220, true, "إكس 70 بلس", "X70 Plus", 59 },
                    { 221, 221, true, "إكس 90 بلس", "X90 Plus", 59 },
                    { 222, 222, true, "داشينغ", "Dashing", 59 },
                    { 223, 223, true, "تي 2", "T2", 59 },
                    { 224, 224, true, "إكس 50", "X50", 59 },
                    { 225, 225, true, "تي 1", "T1", 59 },
                    { 226, 226, true, "جي 700", "G700", 59 },
                    { 227, 227, true, "إيه إكس 7 ماتش", "AX7 MACH", 33 },
                    { 228, 228, true, "شاين", "Shine", 33 },
                    { 229, 229, true, "شاين ماكس", "Shine Max", 33 },
                    { 230, 230, true, "ميج", "Mage", 33 },
                    { 231, 231, true, "هيوج", "Huge", 33 },
                    { 232, 232, true, "7", "7", 33 },
                    { 233, 233, true, "إتش 5", "H5", 32 },
                    { 234, 234, true, "إتش 9", "H9", 32 },
                    { 235, 235, true, "إتش إس 5", "HS5", 32 },
                    { 236, 236, true, "أوسادو", "Ousado", 32 },
                    { 237, 237, true, "إي إتش إس 9", "EHS9", 32 },
                    { 238, 238, true, "إتش إس 3", "HS3", 32 },
                    { 239, 239, true, "إتش 6", "H6", 32 },
                    { 240, 240, true, "غويا", "Guoya", 32 },
                    { 241, 241, true, "إتش إس 7", "HS7", 32 },
                    { 242, 242, true, "جي إس 3 إم زوم", "GS3 EMZOOM", 37 },
                    { 243, 243, true, "جي إس 8 ترافلر", "GS8 Traveller", 37 },
                    { 244, 244, true, "جي إس 8", "GS8", 37 },
                    { 245, 245, true, "إمباو", "Empow", 37 }
                });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[,]
                {
                    { 246, 246, true, "إمباو سبورت", "Empow Sport", 37 },
                    { 247, 247, true, "إم كو", "EMKOO", 37 },
                    { 248, 248, true, "جي إس 3", "GS3", 37 },
                    { 249, 249, true, "جي إس 4", "GS4", 37 },
                    { 250, 250, true, "إم 8", "M8", 37 },
                    { 251, 251, true, "هايبتك إتش تي", "HYPTEC HT", 37 },
                    { 252, 252, true, "آيون إي إس", "AION ES", 37 },
                    { 253, 253, true, "آيون في", "AION V", 37 },
                    { 254, 254, true, "جوليا", "Giulia", 27 },
                    { 255, 255, true, "ستيلفيو", "Stelvio", 27 },
                    { 256, 256, true, "تونالي", "Tonale", 27 },
                    { 257, 257, true, "500 إي", "500e", 26 },
                    { 258, 258, true, "2500", "2500", 48 },
                    { 259, 259, true, "1500 لارامي", "1500 Laramie", 48 },
                    { 260, 260, true, "1500 ريبيل", "1500 Rebel", 48 },
                    { 261, 261, true, "1500 ليميتد", "1500 Limited", 48 },
                    { 262, 262, true, "1500 تنجستين", "1500 Tungsten", 48 },
                    { 263, 263, true, "1500 آر إتش أو", "1500 RHO", 48 },
                    { 264, 264, true, "500 إي", "500E", 28 },
                    { 265, 265, true, "مازدا 3", "Mazda 3", 66 },
                    { 266, 266, true, "مازدا 3 هاتشباك", "Mazda 3 Hatchback", 66 },
                    { 267, 267, true, "سي إكس 3", "CX-3", 66 },
                    { 268, 268, true, "سي إكس 30", "CX-30", 66 },
                    { 269, 269, true, "سي إكس 5", "CX-5", 66 },
                    { 270, 270, true, "سي إكس 9", "CX-9", 66 },
                    { 271, 271, true, "سي إكس 60", "CX-60", 66 },
                    { 272, 272, true, "سي إكس 90", "CX-90", 66 },
                    { 273, 273, true, "داستر", "Duster", 5 },
                    { 274, 274, true, "كوليوس", "Koleos", 5 },
                    { 275, 275, true, "ميجان", "Megane", 5 },
                    { 276, 276, true, "أركانا", "Arkana", 5 },
                    { 277, 277, true, "5 تيربو 3 إي", "5 Turbo 3E", 5 },
                    { 278, 278, true, "إي كيو إي", "EQE", 44 },
                    { 279, 279, true, "إي كيو إس", "EQS", 44 },
                    { 280, 280, true, "الفئة A", "A-Class", 44 },
                    { 281, 281, true, "الفئة C", "C-Class", 44 },
                    { 282, 282, true, "الفئة E", "E-Class", 44 },
                    { 283, 283, true, "الفئة S", "S-Class", 44 },
                    { 284, 284, true, "مايباخ الفئة S", "Maybach S-Class", 44 },
                    { 285, 285, true, "إي كيو إيه", "EQA", 44 },
                    { 286, 286, true, "إي كيو بي", "EQB", 44 },
                    { 287, 287, true, "إي كيو إي", "EQE", 44 }
                });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[,]
                {
                    { 288, 288, true, "مايباخ إي كيو إس إس يو في", "Maybach EQS SUV", 44 },
                    { 289, 289, true, "جي إل إيه", "GLA", 44 },
                    { 290, 290, true, "جي إل بي", "GLB", 44 },
                    { 291, 291, true, "جي إل سي", "GLC", 44 },
                    { 292, 292, true, "جي إل سي كوبيه", "GLC Coupe", 44 },
                    { 293, 293, true, "جي إل إي", "GLE", 44 },
                    { 294, 294, true, "جي إل إي كوبيه", "GLE Coupe", 44 },
                    { 295, 295, true, "الفئة G", "G-Class", 44 },
                    { 296, 296, true, "جي إل إس", "GLS", 44 },
                    { 297, 297, true, "مايباخ جي إل إس", "Maybach GLS", 44 },
                    { 298, 298, true, "جي إل إيه كوبيه", "GLA Coupe", 44 },
                    { 299, 299, true, "إيه إم جي جي تي كوبيه", "AMG GT Coupe", 44 },
                    { 300, 300, true, "إيه إم جي جي تي أربع أبواب", "AMG GT 4-Door", 44 },
                    { 301, 301, true, "إس إل رودستر", "SL Roadster", 44 },
                    { 302, 302, true, "الفئة A هاتشباك", "A-Class Hatchback", 44 },
                    { 303, 303, true, "السلسلة 1", "Series 1", 12 },
                    { 304, 304, true, "السلسلة 2", "Series 2", 12 },
                    { 305, 305, true, "السلسلة 3", "Series 3", 12 },
                    { 306, 306, true, "السلسلة 4", "Series 4", 12 },
                    { 307, 307, true, "السلسلة 5", "Series 5", 12 },
                    { 308, 308, true, "السلسلة 7", "Series 7", 12 },
                    { 309, 309, true, "السلسلة 8 غران كوبيه", "Series 8 Gran Coupe", 12 },
                    { 310, 310, true, "السلسلة 4 مكشوفة", "Series 4 Convertible", 12 },
                    { 311, 311, true, "السلسلة 4 غران كوبيه", "Series 4 Gran Coupe", 12 },
                    { 312, 312, true, "السلسلة 4 كوبيه", "Series 4 Coupe", 12 },
                    { 313, 313, true, "السلسلة 2 غران كوبيه", "Series 2 Gran Coupe", 12 },
                    { 314, 314, true, "السلسلة 2 كوبيه", "Series 2 Coupe", 12 },
                    { 315, 315, true, "إم 2", "M2", 12 },
                    { 316, 316, true, "إكس 1", "X1", 12 },
                    { 317, 317, true, "إكس 2", "X2", 12 },
                    { 318, 318, true, "إكس 3", "X3", 12 },
                    { 319, 319, true, "إكس 4", "X4", 12 },
                    { 320, 320, true, "إكس 5", "X5", 12 },
                    { 321, 321, true, "إكس 6", "X6", 12 },
                    { 322, 322, true, "إم 3", "M3", 12 },
                    { 323, 323, true, "إكس إم", "XM", 12 },
                    { 324, 324, true, "إكس 6 إم", "X6M", 12 },
                    { 325, 325, true, "إكس 5 إم", "X5M", 12 },
                    { 326, 326, true, "إكس 4 إم", "X4M", 12 },
                    { 327, 327, true, "زد 4", "Z4", 12 },
                    { 328, 328, true, "إم 8 كومبيتشن غران كوبيه", "M8 Competition Gran Coupe", 12 },
                    { 329, 329, true, "إم 4 كومبيتشن", "M4 Competition", 12 }
                });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[,]
                {
                    { 330, 330, true, "إم 4 سي إس", "M4 CS", 12 },
                    { 331, 331, true, "إم 3 كومبيتشن", "M3 Competition", 12 },
                    { 332, 332, true, "ماكان", "Macan", 40 },
                    { 333, 333, true, "كاين", "Cayenne", 40 },
                    { 334, 334, true, "باناميرا", "Panamera", 40 },
                    { 335, 335, true, "تايكان", "Taycan", 40 },
                    { 336, 336, true, "911", "911", 40 },
                    { 337, 337, true, "718 بوكستر", "718 Boxster", 40 },
                    { 338, 338, true, "718 كايمان", "718 Cayman", 40 },
                    { 339, 339, true, "إس إي ترون جي تي", "S e-tron GT", 38 },
                    { 340, 340, true, "إس 3 سبورت باك", "S3 SPORTBACK", 38 },
                    { 341, 341, true, "إس 3", "S3", 38 },
                    { 342, 342, true, "إيه 3", "A3", 38 },
                    { 343, 343, true, "آر إس 3", "RS 3", 38 },
                    { 344, 344, true, "آر إس 3 سبورت باك", "RS3 SPORTBACK", 38 },
                    { 345, 345, true, "إيه 5", "A5", 38 },
                    { 346, 346, true, "كيو 5", "Q5", 38 },
                    { 347, 347, true, "إس 5", "S5", 38 },
                    { 348, 348, true, "إيه 8", "A8", 38 },
                    { 349, 349, true, "إيه 8 إل", "A8 L", 38 },
                    { 350, 350, true, "إس 8", "S8", 38 },
                    { 351, 351, true, "كيو 3 سبورت باك", "Q3 SPORTBACK", 38 },
                    { 352, 352, true, "كيو 5 سبورت باك", "Q5 SPORTBACK", 38 },
                    { 353, 353, true, "إس كيو 5 سبورت باك", "SQ5 SPORTBACK", 38 },
                    { 354, 354, true, "كيو 3", "Q3", 38 },
                    { 355, 355, true, "كيو 2", "Q2", 38 },
                    { 356, 356, true, "كيو 5", "Q5", 38 },
                    { 357, 357, true, "إس كيو 5", "SQ5", 38 },
                    { 358, 358, true, "كيو 7", "Q7", 38 },
                    { 359, 359, true, "إس كيو 7", "SQ7", 38 },
                    { 360, 360, true, "كيو 8", "Q8", 38 },
                    { 361, 361, true, "إس كيو 8", "SQ8", 38 },
                    { 362, 362, true, "آر إس كيو 8 بيرفورمانس", "RS Q8 Performance", 38 },
                    { 363, 363, true, "جيتا", "Jetta", 39 },
                    { 364, 364, true, "باسات", "Passat", 39 },
                    { 365, 365, true, "أرتيون", "Arteon", 39 },
                    { 366, 366, true, "تيغوان", "Tiguan", 39 },
                    { 367, 367, true, "تيرامونت", "Teramont", 39 },
                    { 368, 368, true, "توارق", "Touareg", 39 },
                    { 369, 369, true, "جولف", "Golf", 39 },
                    { 370, 370, true, "تي روك", "T-Roc", 39 },
                    { 371, 371, true, "تيغوان", "Tiguan", 39 }
                });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[,]
                {
                    { 372, 372, true, "أماروك", "Amarok", 39 },
                    { 373, 373, true, "كرافتر", "Crafter", 39 },
                    { 374, 374, true, "جولف جي تي آي", "Golf GTI", 39 },
                    { 375, 375, true, "جاغوار إف-بيس", "Jaguar F-PACE", 17 },
                    { 376, 376, true, "جاغوار إي-بيس", "Jaguar E-PACE", 17 },
                    { 377, 377, true, "جاغوار إف تايب", "Jaguar F-TYPE", 17 },
                    { 378, 378, true, "إف تايب زد بي إديشن", "F-TYPE ZP EDITION", 17 },
                    { 379, 379, true, "إف بيس إس في آر", "F-PACE SVR", 17 },
                    { 380, 380, true, "إكس إي إس في بروجيكت 8", "XE SV PROJECT 8", 17 },
                    { 381, 381, true, "جاغوار إف-بيس", "F-PACE Jaguar", 17 },
                    { 382, 382, true, "ديفندر 90", "Defender 90", 18 },
                    { 383, 383, true, "ديفندر 110", "Defender 110", 18 },
                    { 384, 384, true, "ديفندر 130", "Defender 130", 18 },
                    { 385, 385, true, "ديفندر اوكتا", "Defender Octa", 18 },
                    { 386, 386, true, "كلاسيك ديفندير V80", "Classic Defender V80", 18 },
                    { 387, 387, true, "ديسكفري", "Discovery", 18 },
                    { 388, 388, true, "ديسكفري سبورت", "Discovery Sport", 18 },
                    { 389, 389, true, "رينج روفر", "Range Rover", 18 },
                    { 390, 390, true, "رينج روفر سبورت", "Range Rover Sport", 18 },
                    { 391, 391, true, "رينج روفر فيلار", "Range Rover Velar", 18 },
                    { 392, 392, true, "رينج روفر ايفوك", "Range Rover Evoque", 18 },
                    { 393, 393, true, "رينج روفر SV", "Range Rover SV", 18 },
                    { 394, 394, true, "رينج روفر سبورت SV", "Range Rover Sport SV", 18 },
                    { 395, 395, true, "دبليو آر إكس", "WRX", 63 },
                    { 396, 396, true, "فورستر", "Forester", 63 },
                    { 397, 397, true, "كروس تريك", "Crosstrek", 63 },
                    { 436, 436, true, "320", "320", 73 },
                    { 437, 437, true, "إكس 50", "X50", 73 },
                    { 438, 438, true, "إكس 60", "X60", 73 },
                    { 439, 439, true, "620", "620", 73 },
                    { 440, 440, true, "إكس 80", "X80", 73 },
                    { 441, 441, true, "إكس 70", "X70", 73 },
                    { 442, 442, true, "820", "820", 73 },
                    { 443, 443, true, "أوكتافيا", "Octavia", 43 },
                    { 444, 444, true, "سوبرب", "Superb", 43 },
                    { 445, 445, true, "سوبرب WAGON", "Superb Wagon", 43 },
                    { 446, 446, true, "كودياك", "Kodiaq", 43 },
                    { 447, 447, true, "اوكتافيا RS", "Octavia RS", 43 },
                    { 448, 448, true, "كوشاك مونتي كارلو", "Kushaq Monte Carlo", 43 },
                    { 449, 449, true, "كوشاك", "Kushaq", 43 },
                    { 450, 450, true, "كاروك", "Karoq", 43 },
                    { 451, 451, true, "دي ماكس ستاندر", "D-Max Standard", 64 }
                });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[,]
                {
                    { 452, 452, true, "ام يو إكس", "MU-X", 64 },
                    { 453, 453, true, "دي ماكس إل اس", "D-Max LS", 64 },
                    { 454, 454, true, "دي ماكس جي تي", "D-Max GT", 64 },
                    { 455, 455, true, "جراند فيتارا", "Grand Vitara", 65 },
                    { 456, 456, true, "سويفت", "Swift", 65 },
                    { 457, 457, true, "إرتيجا", "Ertiga", 65 },
                    { 458, 458, true, "كاري", "Carry", 65 },
                    { 459, 459, true, "سياز", "Ciaz", 65 },
                    { 460, 460, true, "فيتارا", "Vitara", 65 },
                    { 461, 461, true, "جيمني 3 ابواب", "Jimny 3-Door", 65 },
                    { 462, 462, true, "بالينو", "Baleno", 65 },
                    { 463, 463, true, "ديزاير", "Dzire", 65 },
                    { 464, 464, true, "فرونكس", "Fronx", 65 },
                    { 465, 465, true, "ايكو", "Eeco", 65 },
                    { 466, 466, true, "جيمني 5 أبواب", "Jimny 5-Door", 65 },
                    { 467, 467, true, "أكروس", "Across", 65 },
                    { 468, 468, true, "ونجل 5", "Wingle 5", 61 },
                    { 469, 469, true, "ونجل 7", "Wingle 7", 61 },
                    { 470, 470, true, "باور انديفيجوال", "Power Individual", 61 },
                    { 471, 471, true, "كينج كونج", "King Kong", 61 },
                    { 472, 472, true, "باور كوميرشال", "Power Commercial", 61 },
                    { 473, 473, true, "جي تي اس", "GTS", 68 },
                    { 474, 474, true, "ارتورا", "Artura", 68 },
                    { 475, 475, true, "اس 750", "750S", 68 },
                    { 476, 476, true, "سينا", "Senna", 68 },
                    { 477, 477, true, "سي 4", "C4", 11 },
                    { 478, 478, true, "سي 4 إكس", "C4 X", 11 },
                    { 479, 479, true, "سي 5 إيركروس", "C5 Aircross", 11 },
                    { 480, 480, true, "سي 3", "C3", 11 },
                    { 481, 481, true, "واي", "1", 11 },
                    { 482, 482, true, "إكس", "X", 11 },
                    { 483, 483, true, "7 إكس", "7X", 11 },
                    { 484, 484, true, "تيميراريو", "Temerario", 42 },
                    { 485, 485, true, "ريفويلتو", "Revuelto", 42 },
                    { 486, 486, true, "أوروس إس إي", "Urus SE", 42 },
                    { 487, 487, true, "إس إف 90 سترادالي", "SF90 Stradale", 70 },
                    { 488, 488, true, "296 جي تي بي", "296 GTB", 70 },
                    { 489, 489, true, "اس اف 90 سبايدر", "SF90 Spider", 70 },
                    { 490, 490, true, "فيراري روما", "Ferrari Roma", 70 },
                    { 491, 491, true, "فيراري بورتوفينو ام", "Ferrari Portofino M", 70 },
                    { 492, 492, true, "بنتايجا سبيد", "Bentayga Speed", 41 },
                    { 493, 493, true, "بنتايجا أزور", "Bentayga Azure", 41 }
                });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[,]
                {
                    { 494, 494, true, "بنتايجا قاعدة عجلات ممتدة", "Bentayga Extended Wheelbase", 41 },
                    { 495, 495, true, "كونتيننتال GT كشف", "Continental GT Convertible", 41 },
                    { 496, 496, true, "كونتيننتال GT سبيد", "Continental GT Speed", 41 },
                    { 497, 497, true, "كونتيننتال GT مولينر", "Continental GT Mulliner", 41 },
                    { 498, 498, true, "فانتوم", "Phantom", 14 },
                    { 499, 499, true, "فانتوم ممتد", "Phantom Extended", 14 },
                    { 500, 500, true, "سبيكتر", "Spectre", 14 },
                    { 501, 501, true, "غوست", "Ghost", 14 },
                    { 502, 502, true, "غوست ممتد", "Ghost Extended", 14 },
                    { 503, 503, true, "كولينان", "Cullinan", 14 },
                    { 504, 504, true, "بلاك بادج", "Black Badge", 14 },
                    { 505, 505, true, "ميني جون كوبر وركس", "MINI John Cooper Works", 13 },
                    { 506, 506, true, "ميني كانتريمان الكهربائية", "MINI Countryman Electric", 13 },
                    { 507, 507, true, "ميني كوبر الكهربائية", "MINI Cooper Electric", 13 },
                    { 508, 508, true, "ميني كانتريمان", "MINI Countryman", 13 },
                    { 509, 509, true, "ميني كوبر", "MINI Cooper", 13 },
                    { 510, 510, true, "ميني كوبر خمس أبواب", "MINI Cooper 5-Door", 13 },
                    { 511, 511, true, "ميني آيسمان", "MINI Aceman", 13 },
                    { 512, 512, true, "500", "500", 62 },
                    { 513, 513, true, "300", "300", 62 },
                    { 514, 514, true, "سي 7", "C7", 54 },
                    { 515, 515, true, "سي 5", "C5", 54 },
                    { 516, 516, true, "إي 5", "E5", 54 },
                    { 517, 517, true, "جي 7 إس إتش إس", "J7SHS", 55 },
                    { 518, 518, true, "5", "5", 55 },
                    { 519, 519, true, "7", "7", 55 },
                    { 520, 520, true, "8", "8", 55 },
                    { 525, 525, true, "المنزل المتحرك", "Motorhome", 23 },
                    { 526, 526, true, "جراند أفينيو بلس", "Grand Avenue Plus", 23 },
                    { 527, 527, true, "جراند أفينيو برو", "Grand Avenue Pro", 23 },
                    { 528, 528, true, "إتش 9", "H9", 60 },
                    { 529, 529, true, "إتش 6", "H6", 60 },
                    { 530, 530, true, "جوليان", "Jolion", 60 },
                    { 531, 531, true, "إتش 6 جي تي", "H6 GT", 60 },
                    { 532, 532, true, "جوليان برو", "Jolion Pro", 60 },
                    { 533, 533, true, "إتش 6", "H6 HEV", 60 },
                    { 534, 534, true, "إتش 7", "H7", 60 },
                    { 535, 535, true, "في 7", "V7", 60 },
                    { 536, 536, true, "كيو 50", "Q50", 25 },
                    { 537, 537, true, "كيو إكس 50", "QX50", 25 },
                    { 538, 538, true, "كيو إكس 60", "QX60", 25 },
                    { 539, 539, true, "كيو إكس 80", "QX80", 25 }
                });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[,]
                {
                    { 540, 540, true, "كيو إكس 55", "QX55", 25 },
                    { 541, 541, true, "كورفيت", "Corvette", 29 },
                    { 542, 542, true, "سيلفرادو LD", "Silverado LD", 29 },
                    { 543, 543, true, "سوبربان", "Suburban", 29 },
                    { 544, 544, true, "تاهو", "Tahoe", 29 },
                    { 545, 545, true, "ترافيرس", "Traverse", 29 },
                    { 546, 546, true, "كابتيفا الكهربائية", "Captiva EV", 29 },
                    { 547, 547, true, "جرووف", "Groove", 29 },
                    { 548, 548, true, "كابتيفا", "Captiva PHEV", 29 },
                    { 549, 549, true, "سيلفرادو HD", "Silverado HD", 29 },
                    { 550, 550, true, "إكوينوكس EV", "Equinox EV", 29 },
                    { 551, 551, true, "سبارك EUV", "Spark EUV", 29 },
                    { 552, 552, true, "كورفيت", "Corvette Z06", 29 },
                    { 553, 553, true, "كورفيت", "Corvette ZR1", 29 },
                    { 554, 554, true, "كورفيت", "Corvette E-Ray", 29 },
                    { 555, 555, true, "كابتيفا", "Captiva", 29 },
                    { 556, 556, true, "كروز", "Cruze", 29 },
                    { 574, 574, true, "جيبلي جي تي هايبرد", "Ghibli GT Hybrid", 78 },
                    { 575, 575, true, "ليفانتي جي تي هايبرد", "Levante GT Hybrid", 78 },
                    { 576, 576, true, "جيبلي مودينا", "Ghibli Modena", 78 },
                    { 577, 577, true, "كواتروبورتيه جي تي", "Quattroporte GT", 78 },
                    { 578, 578, true, "جيبلي مودينا اس", "Ghibli Modena S", 78 },
                    { 579, 579, true, "ليفانتي مودينا اس", "Levante Modena S", 78 },
                    { 580, 580, true, "كواتروبورتيه مودينا", "Quattroporte Modena", 78 },
                    { 581, 581, true, "ليفانتي تروفيو", "Levante Trofeo", 78 },
                    { 582, 582, true, "توريس", "Torres", 79 },
                    { 583, 583, true, "كوراندو", "Korando", 79 },
                    { 584, 584, true, "تيفولي", "Tivoli", 79 },
                    { 585, 585, true, "ريكستون", "Rexton", 79 },
                    { 586, 586, true, "إكس إل ڤي", "XLV", 79 },
                    { 587, 587, true, "أكتيون", "Actyon", 79 },
                    { 588, 588, true, "دي 60", "D60", 80 },
                    { 589, 589, true, "دي 60 ماكس", "D60 MAX", 80 },
                    { 590, 590, true, "دي 90", "D90", 80 },
                    { 591, 591, true, "دي 90 برو", "D90 PRO", 80 },
                    { 592, 592, true, "دي 90 ماكس", "D90 MAX", 80 },
                    { 593, 593, true, "جي 50", "G50", 80 },
                    { 594, 594, true, "جي 50 بلس", "G50 PLUS", 80 },
                    { 595, 595, true, "جي 90", "G90", 80 },
                    { 596, 596, true, "جي 70", "G70", 80 },
                    { 597, 597, true, "تورنيدو 60", "Tornado 60", 80 },
                    { 598, 598, true, "تورنيدو 70", "Tornado 70", 80 }
                });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[,]
                {
                    { 599, 599, true, "تورنيدو 90", "Tornado 90", 80 },
                    { 600, 600, true, "تونلاند جي 7", "Tunland G7", 82 },
                    { 601, 601, true, "تونلاند بيك أب في 7 و في 9", "Tunland Pickup V7 & V9", 82 },
                    { 602, 602, true, "تونلاند جي 7 صف واحد", "Tunland G7 Single Row", 82 },
                    { 603, 603, true, "دي بي 12 اس", "DB12 S", 83 },
                    { 604, 604, true, "دي بي 12 كوبيه", "DB12 Coupe", 83 },
                    { 605, 605, true, "دي بي 12 فولانتي", "DB12 Volante", 83 },
                    { 606, 606, true, "دي بي 12 جولدفينجر", "DB12 Goldfinger", 83 },
                    { 607, 607, true, "فالهالا", "Valhalla", 83 },
                    { 608, 608, true, "فانتاج اس", "Vantage S", 83 },
                    { 609, 609, true, "فانتاج", "Vantage", 83 },
                    { 610, 610, true, "فانتاج رودستر", "Vantage Roadster", 83 },
                    { 611, 611, true, "دي بي اكس 707", "DBX707", 83 },
                    { 612, 612, true, "دي بي اكس اس", "DBX S", 83 },
                    { 613, 613, true, "فانكويش", "Vanquish", 83 },
                    { 614, 614, true, "فانكويش فولانتي", "Vanquish Volante", 83 },
                    { 615, 615, true, "تاتا زينون غمارة", "Tata Xenon Single Cab", 93 },
                    { 616, 616, true, "تاتا زينون غمارتين", "Tata Xenon Double Cab", 93 },
                    { 617, 617, true, "1", "1", 93 },
                    { 618, 618, true, "إكس", "X", 93 },
                    { 619, 619, true, "7 إكس", "7X", 93 },
                    { 620, 620, true, "3", "3", 93 },
                    { 621, 621, true, "إكس", "X", 93 },
                    { 622, 622, true, "واي", "Y", 93 },
                    { 623, 623, true, "إس", "S", 93 },
                    { 624, 624, true, "سايبرترك", "Cybertruck", 93 },
                    { 625, 625, true, "رودستر", "Roadster", 93 },
                    { 626, 626, true, "وي روبوت", "We Robot", 93 },
                    { 627, 627, true, "إكس سي 90", "XC90", 85 },
                    { 628, 628, true, "إكس سي 60", "XC60", 85 },
                    { 629, 629, true, "إي إكس 40", "EX40", 85 },
                    { 630, 630, true, "إي سي 40", "EC40", 85 },
                    { 631, 631, true, "إيميا", "Emeya", 86 },
                    { 632, 632, true, "إيميرا", "Emira", 86 },
                    { 633, 633, true, "إليتري", "Eletre", 86 },
                    { 634, 634, true, "هيريتج", "Heritage", 86 },
                    { 635, 635, true, "جي إس 6", "JS6", 88 },
                    { 636, 636, true, "جي إس 4", "JS4", 88 },
                    { 637, 637, true, "جي 7", "J7", 88 },
                    { 638, 638, true, "جي إس 3", "JS3", 88 },
                    { 639, 639, true, "إي 30 إكس", "E30X", 88 },
                    { 640, 640, true, "إس يو في كهربائي", "SUV EV", 90 }
                });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[,]
                {
                    { 641, 641, true, "بيك اب كهربائي", "Pickup EV", 90 },
                    { 642, 642, true, "تي 300", "T300", 91 },
                    { 643, 643, true, "تي 700", "T700", 91 },
                    { 644, 644, true, "تي 700 إل", "T700 L", 91 },
                    { 645, 645, true, "إي 200", "E200", 91 },
                    { 646, 646, true, "1", "1", 87 },
                    { 647, 647, true, "إكس", "X", 87 },
                    { 648, 648, true, "7 إكس", "7X", 87 },
                    { 649, 649, true, "روكس 01", "ROX 01", 89 },
                    { 650, 650, true, "أداماس", "ADAMAS", 89 },
                    { 651, 651, true, "إس 06", "S06", 92 },
                    { 652, 652, true, "إس 07", "S07", 92 },
                    { 653, 653, true, "إس 09", "S09", 92 },
                    { 654, 654, true, "إس 08", "S08", 92 },
                    { 655, 655, true, "في 27", "V27", 81 },
                    { 656, 656, true, "أو 3 تي", "O3T", 81 },
                    { 657, 657, true, "رانجلر", "Wrangler", 94 },
                    { 658, 658, true, "رانجلر 85", "Wrangler 85", 94 },
                    { 659, 659, true, "رانجلر روك سلايد", "Wrangler Rock Slide", 94 },
                    { 660, 660, true, "رانجلر مواب 392", "Wrangler Moab 392", 94 },
                    { 661, 661, true, "رانجلر وايت كاب", "Wrangler White Cap", 94 },
                    { 662, 662, true, "رانجلر ويليز 392", "Wrangler Willys 392", 94 },
                    { 663, 663, true, "جراند شيروكي", "Grand Cherokee", 94 },
                    { 664, 664, true, "جلاديتور", "Gladiator", 94 },
                    { 665, 665, true, "جراند واجونير", "Grand Wagoneer", 94 },
                    { 666, 666, true, "كوماندر", "Commander", 94 },
                    { 667, 667, true, "300", "300", 95 },
                    { 668, 668, true, "2500", "2500", 96 },
                    { 669, 669, true, "1500 لارامي", "1500 Laramie", 96 },
                    { 670, 670, true, "1500 ريبيل", "1500 Rebel", 96 },
                    { 671, 671, true, "1500 ليميتد", "1500 Limited", 96 },
                    { 672, 672, true, "1500 تنجستين", "1500 Tungsten", 96 },
                    { 673, 673, true, "1500 آر إتش أو", "1500 RHO", 96 },
                    { 674, 674, true, "تشانجر", "Challenger", 97 },
                    { 675, 675, true, "تشارجر", "Charger", 97 },
                    { 676, 676, true, "دورانجو", "Durango", 97 },
                    { 677, 677, true, "كونا", "Kona", 7 },
                    { 678, 678, true, "فينيو", "Venue", 7 },
                    { 679, 679, true, "باليسايد", "Palisade", 7 },
                    { 680, 680, true, "اكسنت", "Accent", 7 },
                    { 681, 681, true, "أزيرا", "Azera", 7 },
                    { 682, 682, true, "إلنترا", "Elantra", 7 }
                });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[,]
                {
                    { 683, 683, true, "سنتافي", "Santa Fe", 7 },
                    { 684, 684, true, "سوناتا", "Sonata", 7 },
                    { 685, 685, true, "توسان", "Tucson", 7 },
                    { 686, 686, true, "فيلوستر", "Veloster", 7 },
                    { 687, 687, true, "كريتا", "Creta", 7 },
                    { 688, 688, true, "كريتا جراند", "Grand Creta", 7 },
                    { 689, 689, true, "جراند i10", "Grand i10", 7 },
                    { 690, 690, true, "ستارجيزر", "Stargazer", 7 },
                    { 691, 691, true, "ايونيك 5", "Ioniq 5", 7 },
                    { 692, 692, true, "ايونيك 6", "Ioniq 6", 7 },
                    { 709, 709, true, "جي 90", "G90", 8 },
                    { 710, 710, true, "جي 80", "G80", 8 },
                    { 711, 711, true, "جي 70", "G70", 8 },
                    { 712, 712, true, "جي في 80", "GV80", 8 },
                    { 713, 713, true, "جي في 70", "GV70", 8 },
                    { 714, 714, true, "جي في 60", "GV60", 8 },
                    { 715, 715, true, "جي 80 كهربائي", "G80 EV", 8 },
                    { 716, 716, true, "جي 70 كهربائي", "G70 EV", 8 },
                    { 741, 741, true, "أكاديا", "Acadia", 35 },
                    { 742, 742, true, "أكاديا", "Acadia AT4X", 35 },
                    { 743, 743, true, "أكاديا", "Acadia Denali", 35 },
                    { 744, 744, true, "تيرين", "Terrain", 35 },
                    { 745, 745, true, "تيرين", "Terrain AT4X", 35 },
                    { 746, 746, true, "تيرين", "Terrain Denali", 35 },
                    { 747, 747, true, "يوكن", "Yukon", 35 },
                    { 748, 748, true, "يوكن", "Yukon XL", 35 },
                    { 749, 749, true, "يوكن", "Yukon AT4X", 35 },
                    { 750, 750, true, "يوكن", "Yukon AT4 Ultimate", 35 },
                    { 751, 751, true, "يوكن", "Yukon Denali", 35 },
                    { 752, 752, true, "سييرا", "Sierra LD", 35 },
                    { 753, 753, true, "سييرا", "Sierra HD", 35 },
                    { 754, 754, true, "سييرا", "Sierra AT4X", 35 },
                    { 755, 755, true, "سييرا", "Sierra Denali LD", 35 },
                    { 756, 756, true, "سييرا", "Sierra Denali HD", 35 },
                    { 757, 757, true, "كانيون", "Canyon AT4X", 35 },
                    { 758, 758, true, "إكس تي 4", "XT4", 36 },
                    { 759, 759, true, "ليريك", "LYRIQ", 36 },
                    { 760, 760, true, "إكس تي 6", "XT6", 36 },
                    { 761, 761, true, "إكس تي 5", "XT5", 36 },
                    { 762, 762, true, "إسكاليد", "Escalade", 36 },
                    { 763, 763, true, "إسكاليد V", "Escalade V", 36 },
                    { 764, 764, true, "إسكاليد آي كيو", "Escalade IQ", 36 }
                });

            migrationBuilder.InsertData(
                schema: "LkpVcl",
                table: "VehicleModel",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[,]
                {
                    { 765, 765, true, "إسكاليد آي كيو إل", "Escalade IQL", 36 },
                    { 766, 766, true, "سي تي 5", "CT5", 36 },
                    { 767, 767, true, "سي تي 5 V", "CT5-V", 36 },
                    { 768, 768, true, "سي تي 5 في بلاك وينق", "CT5-V Blackwing", 36 }
                });

            //migrationBuilder.AddForeignKey(
            //    name: "FK_CalculatorSettings_ClientIdType_ClientTypeId",
            //    schema: "Prv",
            //    table: "CalculatorSettings",
            //    column: "ClientTypeId",
            //    principalSchema: "Lkp",
            //    principalTable: "ClientIdType",
            //    principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_CalculatorSettings_ClientIdType_ClientTypeId",
            //    schema: "Prv",
            //    table: "CalculatorSettings");

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 147);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 148);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 149);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 150);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 151);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 152);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 153);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 154);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 155);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 156);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 157);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 158);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 159);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 160);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 161);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 162);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 163);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 164);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 165);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 166);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 167);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 168);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 169);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 170);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 171);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 172);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 173);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 174);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 175);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 176);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 188);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 189);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 190);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 191);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 192);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 193);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 194);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 195);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 196);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 197);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 198);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 199);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 200);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 201);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 202);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 203);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 204);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 205);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 206);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 207);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 208);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 209);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 210);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 211);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 212);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 213);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 214);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 215);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 216);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 217);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 218);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 219);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 220);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 221);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 222);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 223);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 224);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 225);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 226);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 227);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 228);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 229);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 230);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 231);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 232);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 233);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 234);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 235);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 236);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 237);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 238);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 239);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 240);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 241);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 242);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 243);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 244);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 245);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 246);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 247);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 248);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 249);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 250);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 251);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 252);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 253);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 254);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 255);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 256);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 257);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 258);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 259);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 260);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 261);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 262);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 263);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 264);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 265);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 266);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 267);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 268);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 269);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 270);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 271);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 272);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 273);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 274);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 275);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 276);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 277);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 278);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 279);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 280);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 281);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 282);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 283);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 284);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 285);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 286);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 287);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 288);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 289);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 290);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 291);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 292);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 293);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 294);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 295);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 296);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 297);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 298);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 299);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 300);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 301);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 302);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 303);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 304);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 305);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 306);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 307);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 308);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 309);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 310);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 311);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 312);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 313);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 314);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 315);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 316);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 317);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 318);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 319);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 320);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 321);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 322);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 323);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 324);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 325);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 326);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 327);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 328);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 329);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 330);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 331);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 332);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 333);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 334);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 335);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 336);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 337);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 338);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 339);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 340);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 341);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 342);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 343);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 344);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 345);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 346);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 347);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 348);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 349);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 350);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 351);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 352);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 353);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 354);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 355);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 356);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 357);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 358);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 359);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 360);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 361);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 362);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 363);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 364);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 365);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 366);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 367);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 368);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 369);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 370);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 371);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 372);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 373);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 374);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 375);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 376);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 377);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 378);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 379);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 380);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 381);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 382);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 383);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 384);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 385);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 386);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 387);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 388);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 389);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 390);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 391);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 392);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 393);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 394);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 395);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 396);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 397);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 398);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 399);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 400);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 401);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 402);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 403);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 404);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 405);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 406);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 407);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 408);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 409);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 410);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 411);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 412);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 413);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 414);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 415);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 416);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 417);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 418);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 419);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 420);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 421);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 422);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 423);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 424);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 425);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 426);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 427);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 428);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 429);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 430);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 431);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 432);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 433);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 434);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 435);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 436);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 437);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 438);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 439);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 440);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 441);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 442);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 443);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 444);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 445);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 446);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 447);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 448);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 449);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 450);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 451);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 452);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 453);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 454);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 455);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 456);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 457);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 458);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 459);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 460);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 461);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 462);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 463);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 464);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 465);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 466);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 467);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 468);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 469);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 470);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 471);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 472);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 473);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 474);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 475);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 476);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 477);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 478);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 479);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 480);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 481);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 482);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 483);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 484);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 485);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 486);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 487);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 488);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 489);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 490);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 491);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 492);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 493);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 494);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 495);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 496);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 497);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 498);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 499);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 500);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 501);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 502);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 503);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 504);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 505);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 506);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 507);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 508);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 509);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 510);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 511);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 512);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 513);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 514);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 515);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 516);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 517);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 518);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 519);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 520);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 521);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 522);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 523);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 524);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 525);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 526);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 527);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 528);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 529);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 530);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 531);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 532);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 533);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 534);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 535);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 536);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 537);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 538);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 539);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 540);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 541);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 542);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 543);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 544);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 545);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 546);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 547);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 548);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 549);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 550);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 551);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 552);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 553);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 554);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 555);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 556);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 574);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 575);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 576);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 577);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 578);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 579);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 580);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 581);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 582);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 583);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 584);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 585);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 586);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 587);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 588);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 589);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 590);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 591);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 592);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 593);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 594);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 595);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 596);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 597);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 598);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 599);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 600);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 601);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 602);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 603);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 604);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 605);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 606);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 607);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 608);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 609);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 610);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 611);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 612);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 613);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 614);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 615);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 616);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 617);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 618);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 619);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 620);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 621);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 622);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 623);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 624);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 625);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 626);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 627);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 628);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 629);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 630);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 631);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 632);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 633);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 634);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 635);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 636);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 637);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 638);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 639);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 640);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 641);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 642);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 643);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 644);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 645);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 646);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 647);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 648);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 649);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 650);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 651);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 652);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 653);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 654);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 655);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 656);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 657);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 658);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 659);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 660);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 661);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 662);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 663);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 664);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 665);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 666);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 667);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 668);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 669);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 670);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 671);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 672);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 673);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 674);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 675);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 676);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 677);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 678);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 679);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 680);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 681);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 682);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 683);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 684);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 685);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 686);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 687);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 688);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 689);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 690);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 691);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 692);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 709);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 710);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 711);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 712);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 713);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 714);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 715);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 716);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 741);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 742);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 743);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 744);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 745);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 746);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 747);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 748);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 749);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 750);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 751);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 752);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 753);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 754);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 755);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 756);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 757);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 758);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 759);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 760);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 761);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 762);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 763);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 764);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 765);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 766);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 767);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 768);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 782);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 783);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 784);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 785);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 786);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 787);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 788);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 789);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 790);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 791);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 792);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 793);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 794);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 795);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 796);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 797);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 42);

            //migrationBuilder.AlterColumn<int>(
            //    name: "ClientTypeId",
            //    schema: "Prv",
            //    table: "CalculatorSettings",
            //    type: "int",
            //    nullable: false,
            //    defaultValue: 0,
            //    oldClrType: typeof(int),
            //    oldType: "int",
            //    oldNullable: true);

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NameAr", "NameEn", "VehicleSupplierId" },
                values: new object[] { "بى ام دبليو", "BMW", 0 });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NameAr", "NameEn", "VehicleSupplierId" },
                values: new object[] { "Changan", "Changan", 0 });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleMaker",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NameAr", "NameEn", "VehicleSupplierId" },
                values: new object[] { "هوندا", "Honda", 0 });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "The iX", "The iX" });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "The iX1", "The iX1" });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "The iX3", "The iX3" });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "The i4", "The i4" });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "The i5", "The i5" });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[] { 1, "CS35 Plus", "CS35 Plus", 2 });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[] { 2, "CS85", "CS85", 2 });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[] { 3, "CS95", "CS95", 2 });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Code", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[] { 4, "CS75 Plus", "CS75 Plus", 2 });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Code", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[] { 5, "Eado Plus", "Eado Plus", 2 });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Code", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[] { 1, "Accord EHV Sport", "Accord EHV Sport", 3 });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Code", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[] { 2, "Accord EX-l", "Accord EX-l", 3 });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Code", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[] { 3, "Accord 1.5L LX", "Accord 1.5L LX", 3 });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Code", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[] { 4, "Accord 1.5L EX", "Accord 1.5L EX", 3 });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleModel",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Code", "NameAr", "NameEn", "VehicleMakerId" },
                values: new object[] { 5, "Accord 1.5LEX-L", "Accord 1.5LEX-L", 3 });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "الجبر", "Al Jabr" });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "الجزيرة", "Al Jazeerah" });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "الوعلان", "Al Wallan" });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "عبداللطيف جميل", "Abdul Latif Jameel" });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "العيسى", "Alissa" });

            migrationBuilder.UpdateData(
                schema: "LkpVcl",
                table: "VehicleSupplier",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "أخرى", "Other" });

            //migrationBuilder.AddForeignKey(
            //    name: "FK_CalculatorSettings_ClientIdType_ClientTypeId",
            //    schema: "Prv",
            //    table: "CalculatorSettings",
            //    column: "ClientTypeId",
            //    principalSchema: "Lkp",
            //    principalTable: "ClientIdType",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Cascade);
        }
    }
}
