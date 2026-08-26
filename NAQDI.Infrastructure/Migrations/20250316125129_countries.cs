using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class countries : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Nationalities",
                schema: "Lkp",
                table: "Country",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "iso_alpha2_code",
                schema: "Lkp",
                table: "Country",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "Prp",
                table: "AqarProvider",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreateDate",
                value: new DateTime(2025, 3, 16, 15, 51, 28, 59, DateTimeKind.Local).AddTicks(5897));

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "Country",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "Nationalities", "iso_alpha2_code" },
                values: new object[,]
                {
                    { 1, 0, true, "أفغانستان", "Afghanistan", "Afghan", "AF" },
                    { 2, 0, true, "ألبانيا", "Albania", "Albanian", "AL" },
                    { 3, 0, true, "الجزائر", "Algeria", "Algerian", "DZ" },
                    { 4, 0, true, "ساموا الأمريكية", "American Samoa", "American Samoan", "AS" },
                    { 5, 0, true, "أندورا", "Andorra", "Andorran", "AD" },
                    { 6, 0, true, "أنغولا", "Angola", "Angolan", "AO" },
                    { 7, 0, true, "أنغويلا", "Anguilla", "Anguillan", "AI" },
                    { 8, 0, true, "القارة القطبية الجنوبية", "Antarctica", "Antarctic", "AQ" },
                    { 9, 0, true, "أنتيغوا وبربودا", "Antigua and Barbuda", "of Antigua and Barbuda", "AG" },
                    { 10, 0, true, "الأرجنتين", "Argentina", "Argentine", "AR" },
                    { 11, 0, true, "أرمينيا", "Armenia", "Armenian", "AM" },
                    { 12, 0, true, "أروبا", "Aruba", "Aruban", "AW" },
                    { 13, 0, true, "أستراليا", "Australia", "Australian", "AU" },
                    { 14, 0, true, "النمسا", "Austria", "Austrian", "AT" },
                    { 15, 0, true, "أذربيجان", "Azerbaijan", "Azerbaijani", "AZ" },
                    { 16, 0, true, "الباهاما", "Bahamas", "Bahamian", "BS" },
                    { 17, 0, true, "البحرين", "Bahrain", "Bahraini", "BH" },
                    { 18, 0, true, "بنغلاديش", "Bangladesh", "Bangladeshi", "BD" },
                    { 19, 0, true, "بربادوس", "Barbados", "Barbadian", "BB" },
                    { 20, 0, true, "بيلاروس", "Belarus", "Belarusian", "BY" },
                    { 21, 0, true, "بلجيكا", "Belgium", "Belgian", "BE" },
                    { 22, 0, true, "بليز", "Belize", "Belizean", "BZ" },
                    { 23, 0, true, "بنين", "Benin", "Beninese", "BJ" },
                    { 24, 0, true, "برمودا", "Bermuda", "Bermudian", "BM" },
                    { 25, 0, true, "بوتان", "Bhutan", "Bhutanese", "BT" },
                    { 26, 0, true, "بوليفيا", "Bolivia", "Bolivian", "BO" },
                    { 27, 0, true, "البوسنة والهرسك", "Bosnia and Herzegovina", "of Bosnia and Herzegovina", "BA" },
                    { 28, 0, true, "بوتسوانا", "Botswana", "Botswanan", "BW" },
                    { 29, 0, true, "جزيرة بوفيه", "Bouvet Island", "of Bouvet Island", "BV" },
                    { 30, 0, true, "البرازيل", "Brazil", "Brazilian", "BR" },
                    { 31, 0, true, "إقليم المحيط الهندي البريطاني", "British Indian Ocean Territory", "of the British Indian Ocean Territory", "IO" },
                    { 32, 0, true, "بروناي دار السلام", "Brunei Darussalam", "Bruneian", "BN" },
                    { 33, 0, true, "بلغاريا", "Bulgaria", "Bulgarian", "BG" },
                    { 34, 0, true, "بوركينا فاسو", "Burkina Faso", "Burkinabe", "BF" },
                    { 35, 0, true, "بوروندي", "Burundi", "Burundian", "BI" },
                    { 36, 0, true, "كمبوديا", "Cambodia", "Cambodian", "KH" },
                    { 37, 0, true, "الكاميرون", "Cameroon", "Cameroonian", "CM" },
                    { 38, 0, true, "كندا", "Canada", "Canadian", "CA" },
                    { 39, 0, true, "الرأس الأخضر", "Cape Verde", "Cape Verdean", "CV" },
                    { 40, 0, true, "جزر كايمان", "Cayman Islands", "Caymanian", "KY" },
                    { 41, 0, true, "جمهورية أفريقيا الوسطى", "Central African Republic", "Central African", "CF" }
                });

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "Country",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "Nationalities", "iso_alpha2_code" },
                values: new object[,]
                {
                    { 42, 0, true, "تشاد", "Chad", "Chadian", "TD" },
                    { 43, 0, true, "تشيلي", "Chile", "Chilean", "CL" },
                    { 44, 0, true, "الصين", "China", "Chinese", "CN" },
                    { 45, 0, true, "جزيرة الكريسماس", "Christmas Island", "of Christmas Island", "CX" },
                    { 46, 0, true, "جزر كوكوس (كيلينغ)", "Cocos (Keeling) Islands", "of the Cocos (Keeling) Islands", "CC" },
                    { 47, 0, true, "كولومبيا", "Colombia", "Colombian", "CO" },
                    { 48, 0, true, "جزر القمر", "Comoros", "Comorian", "KM" },
                    { 49, 0, true, "الكونغو", "Congo", "Congolese", "CG" },
                    { 50, 0, true, "جزر كوك", "Cook Islands", "of the Cook Islands", "CK" },
                    { 51, 0, true, "كوستاريكا", "Costa Rica", "Costa Rican", "CR" },
                    { 52, 0, true, "كوت ديفوار", "Cote d'Ivoire", "Ivorian", "CI" },
                    { 53, 0, true, "كرواتيا", "Croatia", "Croatian", "HR" },
                    { 54, 0, true, "كوبا", "Cuba", "Cuban", "CU" },
                    { 55, 0, true, "قبرص", "Cyprus", "Cypriot", "CY" },
                    { 56, 0, true, "جمهورية التشيك", "Czech Republic", "Czech", "CZ" },
                    { 57, 0, true, "الدنمارك", "Denmark", "Danish", "DK" },
                    { 58, 0, true, "جيبوتي", "Djibouti", "of Djibouti", "DJ" },
                    { 59, 0, true, "دومينيكا", "Dominica", "of Dominica", "DM" },
                    { 60, 0, true, "جمهورية الدومينيكان", "Dominican Republic", "Dominican", "DO" },
                    { 61, 0, true, "تيمور الشرقية", "Timor-Leste", "of Timor-Leste", "TL" },
                    { 62, 0, true, "الإكوادور", "Ecuador", "Ecuadorian", "EC" },
                    { 63, 0, true, "مصر", "Egypt", "Egyptian", "EG" },
                    { 64, 0, true, "السلفادور", "El Salvador", "Salvadorian", "SV" },
                    { 65, 0, true, "غينيا الاستوائية", "Equatorial Guinea", "of Equatorial Guinea", "GQ" },
                    { 66, 0, true, "إريتريا", "Eritrea", "Eritrean", "ER" },
                    { 67, 0, true, "إستونيا", "Estonia", "Estonian", "EE" },
                    { 68, 0, true, "إثيوبيا", "Ethiopia", "Ethiopian", "ET" },
                    { 69, 0, true, "جزر فوكلاند (مالفيناس)", "Falkland Islands (Malvinas)", "of the Falkland Islands", "FK" },
                    { 70, 0, true, "جزر فارو", "Faroe Islands", "Faeroese", "FO" },
                    { 71, 0, true, "فيجي", "Fiji", "of Fiji", "FJ" },
                    { 72, 0, true, "فنلندا", "Finland", "Finnish", "FI" },
                    { 73, 0, true, "فرنسا", "France", "French", "FR" },
                    { 74, 0, true, "فرنسا متروبوليتان", "France, Metropolitan", "French - Metropolitan", "FX" },
                    { 75, 0, true, "غويانا الفرنسية", "French Guiana", "Guianese", "GF" },
                    { 76, 0, true, "بولينيزيا الفرنسية", "French Polynesia", "Polynesian", "PF" },
                    { 77, 0, true, "الأراضي الجنوبية الفرنسية", "French Southern Territories", "of the French Southern and Antarctic Lands", "TF" },
                    { 78, 0, true, "الغابون", "Gabon", "Gabonese", "GA" },
                    { 79, 0, true, "غامبيا", "Gambia", "Gambian", "GM" },
                    { 80, 0, true, "جورجيا", "Georgia", "Georgian", "GE" },
                    { 81, 0, true, "ألمانيا", "Germany", "German", "DE" },
                    { 82, 0, true, "غانا", "Ghana", "Ghanaian", "GH" },
                    { 83, 0, true, "جبل طارق", "Gibraltar", "Gibraltarian", "GI" }
                });

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "Country",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "Nationalities", "iso_alpha2_code" },
                values: new object[,]
                {
                    { 84, 0, true, "اليونان", "Greece", "Greek", "GR" },
                    { 85, 0, true, "غرينلاند", "Greenland", "Greenlandic", "GL" },
                    { 86, 0, true, "غرينادا", "Grenada", "Grenadian", "GD" },
                    { 87, 0, true, "غوادلوب", "Guadeloupe", "Guadeloupean", "GP" },
                    { 88, 0, true, "غوام", "Guam", "Guamanian", "GU" },
                    { 89, 0, true, "غواتيمالا", "Guatemala", "Guatemalan", "GT" },
                    { 90, 0, true, "غينيا", "Guinea", "Guinean", "GN" },
                    { 91, 0, true, "غينيا بيساو", "Guinea-bissau", "of Guinea-Bissau", "GW" },
                    { 92, 0, true, "غيانا", "Guyana", "Guyanese", "GY" },
                    { 93, 0, true, "هايتي", "Haiti", "Haitian", "HT" },
                    { 94, 0, true, "جزيرة هيرد وجزر ماكدونالد", "Heard and McDonald Islands", "of the Heard Island and McDonald Islands", "HM" },
                    { 95, 0, true, "هندوراس", "Honduras", "Honduran", "HN" },
                    { 96, 0, true, "هونغ كونغ", "Hong Kong", "Hong Kong Chinese", "HK" },
                    { 97, 0, true, "هنغاريا", "Hungary", "Hungarian", "HU" },
                    { 98, 0, true, "آيسلندا", "Iceland", "Icelandic", "IS" },
                    { 99, 0, true, "الهند", "India", "Indian", "IN" },
                    { 100, 0, true, "إندونيسيا", "Indonesia", "Indonesian", "ID" },
                    { 101, 0, true, "إيران (جمهورية إيران الإسلامية)", "Iran (Islamic Republic of)", "Iranian", "IR" },
                    { 102, 0, true, "العراق", "Iraq", "Iraqi", "IQ" },
                    { 103, 0, true, "أيرلندا", "Ireland", "Irish", "IE" },
                    { 104, 0, true, "إسرائيل", "Israel", "Israeli", "IL" },
                    { 105, 0, true, "إيطاليا", "Italy", "Italian", "IT" },
                    { 106, 0, true, "جامايكا", "Jamaica", "Jamaican", "JM" },
                    { 107, 0, true, "اليابان", "Japan", "Japanese", "JP" },
                    { 108, 0, true, "الأردن", "Jordan", "Jordanian", "JO" },
                    { 109, 0, true, "كازاخستان", "Kazakhstan", "Kazakh", "KZ" },
                    { 110, 0, true, "كينيا", "Kenya", "Kenyan", "KE" },
                    { 111, 0, true, "كيريباتي", "Kiribati", "Kiribatian", "KI" },
                    { 112, 0, true, "كوريا الشمالية", "North Korea", "North Korean", "KP" },
                    { 113, 0, true, "كوريا الجنوبية", "South Korea", "South Korean", "KR" },
                    { 114, 0, true, "الكويت", "Kuwait", "Kuwaiti", "KW" },
                    { 115, 0, true, "قيرغيزستان", "Kyrgyzstan", "Kyrgyz", "KG" },
                    { 116, 0, true, "لاوس (جمهورية لاو الديمقراطية الشعبية)", "Laos (Lao People's Democratic Republic)", "Lao", "LA" },
                    { 117, 0, true, "لاتفيا", "Latvia", "Latvian", "LV" },
                    { 118, 0, true, "لبنان", "Lebanon", "Lebanese", "LB" },
                    { 119, 0, true, "ليسوتو", "Lesotho", "of Lesotho", "LS" },
                    { 120, 0, true, "ليبيريا", "Liberia", "Liberian", "LR" },
                    { 121, 0, true, "ليبيا (الجماهيرية العربية الليبية)", "Libya (Libyan Arab Jamahiriya)", "Libyan", "LY" },
                    { 122, 0, true, "ليختنشتاين", "Liechtenstein", "of Liechtenstein", "LI" },
                    { 123, 0, true, "ليتوانيا", "Lithuania", "Lithuanian", "LT" },
                    { 124, 0, true, "لوكسمبورغ", "Luxembourg", "Luxembourgish", "LU" },
                    { 125, 0, true, "ماكاو", "Macao", "Macanese", "MO" }
                });

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "Country",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "Nationalities", "iso_alpha2_code" },
                values: new object[,]
                {
                    { 126, 0, true, "جمهورية مقدونيا الشمالية", "Republic of North Macedonia", "of Macedonia", "MK" },
                    { 127, 0, true, "مدغشقر", "Madagascar", "Malagasy", "MG" },
                    { 128, 0, true, "مالاوي", "Malawi", "Malawian", "MW" },
                    { 129, 0, true, "ماليزيا", "Malaysia", "Malaysian", "MY" },
                    { 130, 0, true, "المالديف", "Maldives", "Maldivian", "MV" },
                    { 131, 0, true, "مالي", "Mali", "Malian", "ML" },
                    { 132, 0, true, "مالطا", "Malta", "Maltese", "MT" },
                    { 133, 0, true, "جزر مارشال", "Marshall Islands", "Marshallese", "MH" },
                    { 134, 0, true, "مارتينيك", "Martinique", "Martinican", "MQ" },
                    { 135, 0, true, "موريتانيا", "Mauritania", "Mauritanian", "MR" },
                    { 136, 0, true, "موريشيوس", "Mauritius", "Mauritian", "MU" },
                    { 137, 0, true, "مايوت", "Mayotte", "Mahoran", "YT" },
                    { 138, 0, true, "المكسيك", "Mexico", "Mexican", "MX" },
                    { 139, 0, true, "ولايات ميكرونيزيا الموحدة", "Micronesia, Federated States of", "of Micronesia", "FM" },
                    { 140, 0, true, "جمهورية مولدوفا", "Moldova, Republic of", "Moldovan", "MD" },
                    { 141, 0, true, "موناكو", "Monaco", "Monegasque", "MC" },
                    { 142, 0, true, "منغوليا", "Mongolia", "Mongolian", "MN" },
                    { 143, 0, true, "مونتسيرات", "Montserrat", "Montserratian", "MS" },
                    { 144, 0, true, "المغرب", "Morocco", "Moroccan", "MA" },
                    { 145, 0, true, "موزمبيق", "Mozambique", "Mozambican", "MZ" },
                    { 146, 0, true, "ميانمار", "Myanmar", "Burmese; of Myanmar", "MM" },
                    { 147, 0, true, "ناميبيا", "Namibia", "Namibian", "NA" },
                    { 148, 0, true, "ناورو", "Nauru", "Nauruan", "NR" },
                    { 149, 0, true, "نيبال", "Nepal", "Nepalese", "NP" },
                    { 150, 0, true, "هولندا", "Netherlands", "Dutch", "NL" },
                    { 151, 0, true, "جزر الأنتيل الهولندية", "Netherlands Antilles", "of the Netherlands Antilles", "AN" },
                    { 152, 0, true, "كاليدونيا الجديدة", "New Caledonia", "New Caledonian", "NC" },
                    { 153, 0, true, "نيوزيلندا", "New Zealand", "of New Zealand", "NZ" },
                    { 154, 0, true, "نيكاراغوا", "Nicaragua", "Nicaraguan", "NI" },
                    { 155, 0, true, "النيجر", "Niger", "Nigerien", "NE" },
                    { 156, 0, true, "نيجيريا", "Nigeria", "Nigerian", "NG" },
                    { 157, 0, true, "نييوي", "Niue", "Niuean", "NU" },
                    { 158, 0, true, "جزيرة نورفولك", "Norfolk Island", "of Norfolk Island", "NF" },
                    { 159, 0, true, "جزر ماريانا الشمالية", "Northern Mariana Islands", "of the Northern Mariana Islands", "MP" },
                    { 160, 0, true, "النرويج", "Norway", "Norwegian", "NO" },
                    { 161, 0, true, "عمان", "Oman", "Omani", "OM" },
                    { 162, 0, true, "باكستان", "Pakistan", "Pakistani", "PK" },
                    { 163, 0, true, "بالاو", "Palau", "Palauan", "PW" },
                    { 164, 0, true, "بنما", "Panama", "Panamanian", "PA" },
                    { 165, 0, true, "بابوا غينيا الجديدة", "Papua New Guinea", "of Papua New Guinea", "PG" },
                    { 166, 0, true, "باراغواي", "Paraguay", "Paraguayan", "PY" },
                    { 167, 0, true, "بيرو", "Peru", "Peruvian", "PE" }
                });

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "Country",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "Nationalities", "iso_alpha2_code" },
                values: new object[,]
                {
                    { 168, 0, true, "الفلبين", "Philippines", "Philippine", "PH" },
                    { 169, 0, true, "بيتكيرن", "Pitcairn", "Pitcairner", "PN" },
                    { 170, 0, true, "بولندا", "Poland", "Polish", "PL" },
                    { 171, 0, true, "البرتغال", "Portugal", "Portuguese", "PT" },
                    { 172, 0, true, "بورتوريكو", "Puerto Rico", "Puerto Rican", "PR" },
                    { 173, 0, true, "قطر", "Qatar", "Qatari", "QA" },
                    { 174, 0, true, "ريونيون", "Reunion", "Reunionese", "RE" },
                    { 175, 0, true, "رومانيا", "Romania", "Romanian", "RO" },
                    { 176, 0, true, "الاتحاد الروسي", "Russian Federation", "Russian", "RU" },
                    { 177, 0, true, "رواندا", "Rwanda", "Rwandan", "RW" },
                    { 178, 0, true, "سانت كيتس ونيفيس", "Saint Kitts and Nevis", "of Saint Kitts and Nevis", "KN" },
                    { 179, 0, true, "سانت لوسيا", "Saint Lucia", "Saint Lucian", "LC" },
                    { 180, 0, true, "سانت فينسنت والغرينادين", "Saint Vincent and the Grenadines", "Vincentian", "VC" },
                    { 181, 0, true, "ساموا", "Samoa", "Samoan", "WS" },
                    { 182, 0, true, "سان مارينو", "San Marino", "of San Marino", "SM" },
                    { 183, 0, true, "ساو تومي وبرينسيبي", "Sao Tome and Principe", "of Sao Tome and Principe", "ST" },
                    { 184, 0, true, "المملكة العربية السعودية", "Saudi Arabia", "Saudi Arabian", "SA" },
                    { 185, 0, true, "السنغال", "Senegal", "Senegalese", "SN" },
                    { 186, 0, true, "سيشل", "Seychelles", "of Seychelles", "SC" },
                    { 187, 0, true, "سيراليون", "Sierra Leone", "Sierra Leonean", "SL" },
                    { 188, 0, true, "سنغافورة", "Singapore", "Singaporean", "SG" },
                    { 189, 0, true, "سلوفاكيا", "Slovakia", "Slovak", "SK" },
                    { 190, 0, true, "سلوفينيا", "Slovenia", "Slovenian", "SI" },
                    { 191, 0, true, "جزر سليمان", "Solomon Islands", "of the Solomon Islands", "SB" },
                    { 192, 0, true, "الصومال", "Somalia", "Somali", "SO" },
                    { 193, 0, true, "جنوب أفريقيا", "South Africa", "South African", "ZA" },
                    { 194, 0, true, "جورجيا الجنوبية وجزر ساندويتش الجنوبية", "South Georgia and the South Sandwich Islands", "of South Georgia and the South Sandwich Islands", "GS" },
                    { 195, 0, true, "إسبانيا", "Spain", "Spanish", "ES" },
                    { 196, 0, true, "سريلانكا", "Sri Lanka", "Sri Lankan", "LK" },
                    { 197, 0, true, "سانت هيلينا وأسنسيون وتريستان دا كونها", "Saint Helena, Ascension and Tristan da Cunha", "Saint Helenian", "SH" },
                    { 198, 0, true, "سانت بيير وميكلون", "Saint Pierre and Miquelon", "of Saint Pierre and Miquelon", "PM" },
                    { 199, 0, true, "السودان", "Sudan", "Sudanese", "SD" },
                    { 200, 0, true, "سورينام", "Suriname", "Surinamese", "SR" },
                    { 201, 0, true, "سفالبارد وجان ماين", "Svalbard and Jan Mayen Islands", "of Svalbard", "SJ" },
                    { 202, 0, true, "إسواتيني", "Eswatini", "Swazi", "SZ" },
                    { 203, 0, true, "السويد", "Sweden", "Swedish", "SE" },
                    { 204, 0, true, "سويسرا", "Switzerland", "Swiss", "CH" },
                    { 205, 0, true, "الجمهورية العربية السورية", "Syrian Arab Republic", "Syrian", "SY" },
                    { 206, 0, true, "تايوان", "Taiwan", "Taiwanese", "TW" },
                    { 207, 0, true, "طاجيكستان", "Tajikistan", "Tajik", "TJ" },
                    { 208, 0, true, "جمهورية تنزانيا المتحدة", "Tanzania, United Republic of", "Tanzanian", "TZ" },
                    { 209, 0, true, "تايلاند", "Thailand", "Thai", "TH" }
                });

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "Country",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "Nationalities", "iso_alpha2_code" },
                values: new object[,]
                {
                    { 210, 0, true, "توغو", "Togo", "Togolese", "TG" },
                    { 211, 0, true, "توكيلاو", "Tokelau", "Tokelauan", "TK" },
                    { 212, 0, true, "تونغا", "Tonga", "Tongan", "TO" },
                    { 213, 0, true, "ترينيداد وتوباغو", "Trinidad and Tobago", "of Trinidad and Tobago", "TT" },
                    { 214, 0, true, "تونس", "Tunisia", "Tunisian", "TN" },
                    { 215, 0, true, "تركيا", "Turkey", "Turkish", "TR" },
                    { 216, 0, true, "تركمانستان", "Turkmenistan", "Turkmen", "TM" },
                    { 217, 0, true, "جزر توركس وكايكوس", "Turks and Caicos Islands", "of the Turks and Caicos Islands", "TC" },
                    { 218, 0, true, "توفالو", "Tuvalu", "Tuvaluan", "TV" },
                    { 219, 0, true, "أوغندا", "Uganda", "Ugandan", "UG" },
                    { 220, 0, true, "أوكرانيا", "Ukraine", "Ukrainian", "UA" },
                    { 221, 0, true, "الإمارات العربية المتحدة", "United Arab Emirates", "Emirati", "AE" },
                    { 222, 0, true, "المملكة المتحدة", "United Kingdom", "British", "GB" },
                    { 223, 0, true, "الولايات المتحدة الأمريكية", "United States of America", "American", "US" },
                    { 224, 0, true, "جزر الولايات المتحدة الصغيرة النائية", "United States Minor Outlying Islands", "of United States Minor Outlying Islands", "UM" },
                    { 225, 0, true, "أوروغواي", "Uruguay", "Uruguayan", "UY" },
                    { 226, 0, true, "أوزبكستان", "Uzbekistan", "Uzbek", "UZ" },
                    { 227, 0, true, "فانواتو", "Vanuatu", "Vanuatuan", "VU" },
                    { 228, 0, true, "الكرسي الرسولي", "Holy See", "of the Holy See (of the Vatican)", "VA" },
                    { 229, 0, true, "فنزويلا", "Venezuela", "Venezuelan", "VE" },
                    { 230, 0, true, "فيتنام", "Vietnam", "Vietnamese", "VN" },
                    { 231, 0, true, "جزر العذراء (البريطانية)", "Virgin Islands (British)", "of the British Virgin Islands", "VG" },
                    { 232, 0, true, "جزر العذراء (الأمريكية)", "Virgin Islands (U.S.)", "of the US Virgin Islands", "VI" },
                    { 233, 0, true, "جزر واليس وفوتونا", "Wallis and Futuna Islands", "of the Wallis and Futuna Islands", "WF" },
                    { 234, 0, true, "الصحراء الغربية", "Western Sahara", "Sahrawi", "EH" },
                    { 235, 0, true, "اليمن", "Yemen", "Yemeni", "YE" },
                    { 236, 0, true, "يوغوسلافيا", "Yugoslavia", "Yugoslavian", "YU" },
                    { 237, 0, true, "زائير", "Zaire", "of Zaire", "ZR" },
                    { 238, 0, true, "زامبيا", "Zambia", "Zambian", "ZM" },
                    { 239, 0, true, "زيمبابوي", "Zimbabwe", "Zimbabwean", "ZW" },
                    { 242, 0, true, "صربيا", "Serbia", "Serbian", "RS" },
                    { 243, 0, true, "الجبل الأسود", "Montenegro", "Montenegran", "ME" },
                    { 244, 0, true, "فلسطين، دولة", "Palestine, State of", "Palestinian", "PS" },
                    { 245, 0, true, "جنوب السودان", "South Sudan", "South Sudanese", "SS" },
                    { 246, 0, true, "سانت مارتن (الجزء الفرنسي)", "Saint Martin (French Part)", "of Saint Martin", "MF" },
                    { 247, 0, true, "جمهورية الكونغو الديمقراطية", "Congo (the Democratic Republic of the)", "Congolese", "CD" },
                    { 248, 0, true, "صربيا والجبل الأسود", "Serbia and Montenegro", "Serbian", "CS" },
                    { 249, 0, true, "جزر آلاند", "Åland Islands", "Finnish (Åland Islands)", "AX" },
                    { 250, 0, true, "سانت بارتيليمي", "Saint Barthélemy", "French (Saint-Barthélemy)", "BL" },
                    { 251, 0, true, "بونير وسانت أوستاتيوس وسابا", "Bonaire, Sint Eustatius and Saba", "Dutch (Bonaire, Sint Eustatius and Saba)", "BQ" },
                    { 252, 0, true, "كوراساو", "Curaçao", "Dutch (Curaçao)", "CW" },
                    { 253, 0, true, "غيرنزي", "Guernsey", "British (Guernsey)", "GG" }
                });

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "Country",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "Nationalities", "iso_alpha2_code" },
                values: new object[,]
                {
                    { 254, 0, true, "جزيرة مان", "Isle of Man", "British (Isle of Man)", "IM" },
                    { 255, 0, true, "جيرسي", "Jersey", "British (Jersey)", "JE" },
                    { 256, 0, true, "بورما", "Burma", "Burmese", "BU" },
                    { 257, 0, true, "سينت مارتن (الجزء الهولندي)", "Sint Maarten (Dutch part)", "Dutch (Sint Maarten)", "SX" },
                    { 258, 0, true, "كوسوفو", "Kosovo", "Kosovar", "QO" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 147);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 148);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 149);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 150);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 151);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 152);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 153);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 154);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 155);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 156);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 157);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 158);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 159);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 160);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 161);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 162);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 163);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 164);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 165);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 166);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 167);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 168);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 169);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 170);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 171);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 172);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 173);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 174);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 175);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 176);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 177);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 178);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 179);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 180);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 181);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 182);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 183);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 184);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 185);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 186);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 187);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 188);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 189);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 190);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 191);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 192);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 193);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 194);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 195);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 196);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 197);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 198);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 199);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 200);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 201);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 202);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 203);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 204);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 205);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 206);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 207);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 208);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 209);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 210);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 211);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 212);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 213);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 214);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 215);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 216);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 217);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 218);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 219);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 220);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 221);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 222);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 223);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 224);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 225);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 226);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 227);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 228);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 229);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 230);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 231);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 232);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 233);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 234);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 235);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 236);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 237);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 238);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 239);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 242);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 243);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 244);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 245);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 246);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 247);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 248);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 249);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 250);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 251);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 252);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 253);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 254);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 255);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 256);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 257);

            migrationBuilder.DeleteData(
                schema: "Lkp",
                table: "Country",
                keyColumn: "Id",
                keyValue: 258);

            migrationBuilder.DropColumn(
                name: "Nationalities",
                schema: "Lkp",
                table: "Country");

            migrationBuilder.DropColumn(
                name: "iso_alpha2_code",
                schema: "Lkp",
                table: "Country");
        }
    }
}
