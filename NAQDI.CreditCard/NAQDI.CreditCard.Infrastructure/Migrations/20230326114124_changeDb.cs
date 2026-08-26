using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.CreditCard.Infrastructure.Migrations
{
    public partial class changeDb : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Limit",
                table: "FundingResponse");

            migrationBuilder.AddColumn<decimal>(
                name: "PercentageValue",
                table: "FundingFees",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { " بطاقة بلاتينيوم الائتمانية ", "Platinum Credit Card" });

            migrationBuilder.UpdateData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "NameAr", "NameEn" },
                values: new object[] { 2, " بطاقة بلاتينيوم بلس ", "Platinum Plus Card" });

            migrationBuilder.UpdateData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "NameAr", "NameEn" },
                values: new object[] { 3, " بطاقة مزيد للاسترجاع النقدي ", "More Cash Recovery Card" });

            migrationBuilder.UpdateData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "NameAr", "NameEn" },
                values: new object[] { 4, " بطاقة إنفينيت ", "Infinite Card" });

            migrationBuilder.UpdateData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "NameAr", "NameEn" },
                values: new object[] { 5, " بطاقة فيزا الكلاسيكية ", "Classic Visa Card" });

            migrationBuilder.UpdateData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "NameAr", "NameEn" },
                values: new object[] { 6, " بطاقة ماستر كارد كلاسيك ", "Mastercard Classic Card" });

            migrationBuilder.UpdateData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "NameAr", "NameEn" },
                values: new object[] { 7, " بطاقة فيزا الذهبية ", "Visa Gold Card" });

            migrationBuilder.InsertData(
                table: "CreditCardsProduct",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 8, 8, true, " بطاقة ماستر كارد الذهبية ", "Master Cardold Card" },
                    { 9, 9, true, " بطاقة فيزا الذهبية توافق ", "Visa Gold Card Agrees" },
                    { 10, 10, true, " Visa Classic ", "Visa Classic" },
                    { 11, 11, true, " بطاقة ماستر كارد تيتانيوم ", "Master CardTitanium Card" },
                    { 12, 12, true, " بطاقة ماستر كارد بلاتينيوم ", "Mastercard Platinum Card" },
                    { 13, 13, true, " بطاقة فيزا بلاتينيوم ", "Visa Platinum Card" },
                    { 14, 14, true, "  بطاقة فيزا بلاتينيوم توافق ", "Visa Platinum Card Agrees" },
                    { 15, 15, true, " بطاقة فيزا سيجنتشر ", "Visa Signal Card" },
                    { 16, 16, true, " بطاقة فيزا انفينيت ", "Visa Infinite Card" },
                    { 17, 17, true, " بطاقة ماستر كارد وورلد ", "World Card" },
                    { 18, 18, true, "بطاقة فيزا انفينيت توافق", "Visa Infinite card agrees  " },
                    { 19, 19, true, "  بطاقة فيزا الخطوط الجوية الفرنسية و الملكية الهولندية - بلاتينيوم", "Visa card for French and Royal Netherlands - Platinum Airlines" },
                    { 20, 20, true, "  بطاقة فيزا الخطوط الجوية الفرنسية و الملكية الهولندية - سيجنتشر", "Visa card for French and Royal Dutch Airlines - Siegencher" },
                    { 21, 21, true, "  بطاقة فيزا إنفينيت الخطوط الجوية الفرنسية و الملكية الهولندية", "Visa Infinite card for French and Royal Dutch Airlines" },
                    { 22, 22, true, " بطاقة فيزا بلاتينيوم توافق الخطوط الجوية الفرنسية و الملكية الهولندية", "Visa Platinum card approves French and Royal Dutch Airlines" },
                    { 23, 23, true, "  بطاقة فيزا سيجنتشر توافق الخطوط الجوية الفرنسية و الملكية الهولندية", "Visa Siegencher card agrees with French and Royal Dutch Airlines" },
                    { 24, 24, true, " بطاقة فيزا إنفينيت توافق الخطوط الجوية الفرنسية و الملكية الهولندية", "Visa Infinite card approves French and Royal Dutch Airlines" },
                    { 25, 25, true, "بطاقة رواتب العمالة المنزلية - أجرك", "Property Worker's Salary Card  - Your Wage" },
                    { 26, 26, true, " بطاقة الذهبية", "Gold Card" },
                    { 27, 27, true, " بطاقة التايتينيوم", "Titinium Card" },
                    { 28, 28, true, " بطاقة البلاتينية", "Platinum Card" },
                    { 29, 29, true, "  بطاقة وورلد", "World Card" },
                    { 30, 30, true, " بطاقة الفرسان البلاتينية", "Platinum Cavalry Card" },
                    { 31, 31, true, "  بطاقة الفرسان فيزا الحد الائتماني المنخفض للحد الائتماني اقل من ١٠٠٠", "Riders Visa has a low credit limit of less than 1000" },
                    { 32, 32, true, "  بطاقة قطاف تيتانيوم", "Titanium Hook Card" },
                    { 33, 33, true, "بطاقة الحد الأدنى قطاف تيتانيوم", "Minimum Card Titanium Hat" },
                    { 34, 34, true, " بطاقة الفرسان فيزا الحد الائتماني المنخفض للحد الائتماني أكثر من ١٠٠٠", "Riders Visa Credit Low Credit Limit over 1000" },
                    { 35, 35, true, " بطاقة ماستركارد تيتانيوم الائتمانية", "Mastercard Titanium Credit Card" },
                    { 36, 36, true, "  بطاقة ماستر كارد ورلدإليت الائتمانية", "Mastercard Worldalet Credit Card" },
                    { 37, 37, true, "  بطاقة أجواء إنفينيت الائتمانية", "Infinite Weather Credit Card" },
                    { 38, 38, true, "	بطاقة أجواء سيجنتشر الائتمانية", "Siegencher's Weather Credit Card" },
                    { 39, 39, true, "  بطاقة أجواء البلاتينية الائتمانية", "Platinum Weather Credit Card" },
                    { 40, 40, true, "  بطاقات الجزيرة إنفينبت الائتمانية", "Island Infinite credit cards" },
                    { 41, 41, true, "	بطاقات الجزيرة البلاتينية الائتمانية", "Island's Platinum Credit Cards" },
                    { 42, 42, true, " بطاقات الجزيرة الكلاسيكية الائتمانية", "Island Classic credit cards" }
                });

            migrationBuilder.InsertData(
                table: "CreditCardsProduct",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 43, 43, true, "  بطاقة العملات ذات الحد الائتماني المنخفض", "Low Credit Limit Currency Card" },
                    { 44, 45, true, "  بطاقة طموح ذات الحد الائتماني المنخفض", "An ambitious low - credit card" },
                    { 45, 46, true, " بطاقة ساب بريميير", "Saab Premier Card" },
                    { 46, 47, true, " بطاقة ساب الإمارات", "Saab UAE Card" },
                    { 47, 48, true, "  بطاقة ساب أدفانس", "Saab Advans Card" },
                    { 48, 49, true, "  بطاقة ساب البلاتينية", "Saab Platinum Card" },
                    { 49, 50, true, "  بطاقة ساب تيتانيوم", "Saab Titanium Card" },
                    { 50, 51, true, " ساب بطاقتي", "Sap my card" },
                    { 51, 52, true, "  بطاقة ساب الكلاسيكية", "SAP Classic Card" },
                    { 52, 53, true, " بطاقة ساب عملتي", "Saab's card did my job." },
                    { 53, 54, true, "ماستركارد تيتانيوم", "Mastercard Titanium " },
                    { 54, 55, true, " فيزا الأساسية * للعملاء الحاليين", "Basic Visa * for existing clients" },
                    { 55, 56, true, "ماستركارد بلاتينيوم", "Mastercard Platinum " },
                    { 56, 57, true, "  فيزا بلاتينيوم * للعملاء الحاليين", "Visa Platinum * for current customers" },
                    { 57, 58, true, " بطاقة بلاتينيوم", "Platinum Card" },
                    { 58, 59, true, " بطاقة سيجنيتشر", "Signitcher Card" },
                    { 59, 60, true, " بطاقة انفينيت", "Infinite Card" },
                    { 60, 61, true, " البطاقات الإئتمانية(حسم شهري)", "Credit cards(monthly resolution)" },
                    { 61, 62, true, "  بطاقة ائتمانية منخفضة الرصيد(تسوق)", "Low credit card(shopping)" },
                    { 62, 63, true, " بطاقة ائتمانية منخفضة الرصيد", "Low - balance credit card" },
                    { 63, 64, true, "  بطاقة الفرسان منخفضة الرصيد", "Low - balance cavalry card" },
                    { 64, 65, true, "	بطاقة سفر بلس منخفضة الرصيد", "Paul's low-balance travel card" },
                    { 65, 66, true, " بطاقة وورلد ماستركارد الائتمانية", "World Mastercard credit card " },
                    { 66, 67, true, "  بطاقة فيزا سيغنتشر الائتمانية", "Visa Seguncher Credit Card" },
                    { 67, 68, true, "  بطاقة وورلد إيليت ماستركارد الائتمانية", "World Ellet Mastercard credit card" },
                    { 68, 69, true, "  بطاقة فيزا سيغنتشر كاش باك الائتمانية", "Visa Tech Cash Pak Credit Card" },
                    { 69, 70, true, "  بطاقة فيزا سيغنتشر الائتمانية للسيدات", "Visa Singer Ladies Credit Card" },
                    { 70, 71, true, " بطاقة فيزا البلاتينية الائتمانية", "Visa Platinum Credit Card" },
                    { 71, 72, true, "  بطاقة تيتانيوم الائتمانية ماستركارد", "Titanium Credit Card Mastercard" },
                    { 72, 73, true, "  بطاقة مسبقة الدفع", "Pre - payment card" },
                    { 73, 74, true, "  البطاقة الرقمية", "Digital Card" },
                    { 74, 75, true, "  العادية(بلاتينية)", "Normal(platinum) " },
                    { 75, 76, true, "  المملكة(بلاتينية)", "The Kingdom(Platinum)" },
                    { 76, 77, true, " سوني(بلاتينية)", "Sony(Platinum)" },
                    { 77, 78, true, "  بطاقة فيزا الفضية", "Visa Silver Card" },
                    { 78, 79, true, "  بطاقة فيزا الذهبية", "Visa Gold Card" },
                    { 79, 80, true, "  بطاقة فيزا البلاتينية", "Visa Platinum Card" },
                    { 80, 81, true, "  فيزا سيغنتشر", "Visa Seguncher" },
                    { 81, 82, true, " بطاقة ماستركارد الكلاسيكية", "Classic Mastercard Card" },
                    { 82, 83, true, " ماستركارد تيتانيوم", "Mastercard Titanium" },
                    { 83, 84, true, "  بطاقة ماستركارد البلاتينية", "Mastercard Platinum Card" },
                    { 84, 85, true, "  بطاقة وورلد", "World Card" }
                });

            migrationBuilder.InsertData(
                table: "CreditCardsProduct",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 85, 86, true, " البطاقة البلاتينية", "Platinum Card" },
                    { 86, 87, true, " بطاقة فيزا الفضية الائتمانية", "Visa Silver Credit Card" },
                    { 87, 88, true, "  بطاقة فيزا البلاتينية", "Visa Platinum Card" },
                    { 88, 89, true, " بطاقة فيزا سيغنتشر", "Visa Seguncher Card" },
                    { 89, 90, true, "  بطاقة فيزا انفينيت", "Visa Infinite Card" },
                    { 90, 91, true, " بطاقة انفينيت", "Infinite Card" },
                    { 91, 92, true, " بطاقة سيغنتشر", "Signitcher Card" },
                    { 92, 93, true, " بطاقة أميال العربي ورلد", "Arab World Miles Card" },
                    { 93, 94, true, " بطاقة أميال العربي", "Arab Miles Card" },
                    { 94, 95, true, " بطاقة بلاتينوم", "Platinum Card" },
                    { 95, 96, true, " بطاقة تيتـانيــوم", "Titanium Card" },
                    { 96, 97, true, " بطاقة كلاسيك ", "Classic Card and Gold " }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DropColumn(
                name: "PercentageValue",
                table: "FundingFees");

            migrationBuilder.AddColumn<decimal>(
                name: "Limit",
                table: "FundingResponse",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "NameAr", "NameEn" },
                values: new object[] { "تمويل جديد بتحويل راتب", "Personal Finance with Salary Transfer" });

            migrationBuilder.UpdateData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "NameAr", "NameEn" },
                values: new object[] { 3, "تمويل جديد بدون تحويل راتب", "Personal Finance without Salary Transfer" });

            migrationBuilder.UpdateData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "NameAr", "NameEn" },
                values: new object[] { 4, "تمويل تعليمى", "Education Finance" });

            migrationBuilder.UpdateData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "NameAr", "NameEn" },
                values: new object[] { 5, "شراء مديونية", "Loan Buyout" });

            migrationBuilder.UpdateData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "NameAr", "NameEn" },
                values: new object[] { 6, "إعادة تمويل ", "Refinance" });

            migrationBuilder.UpdateData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "NameAr", "NameEn" },
                values: new object[] { 8, " تمويل المتقاعدين", "Retiree financing" });

            migrationBuilder.UpdateData(
                table: "CreditCardsProduct",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "NameAr", "NameEn" },
                values: new object[] { 9, "أخرى", "Other" });
        }
    }
}
