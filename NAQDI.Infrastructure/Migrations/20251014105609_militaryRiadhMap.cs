using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class militaryRiadhMap : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MilitaryJobTitleRiaydhBank",
                schema: "Lkp",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MilitaryJobTitleRiaydhBank", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MilitaryJobTitleRiaydhBankMapping",
                schema: "Lkp",
                columns: table => new
                {
                    MilitaryJobTitleId = table.Column<int>(type: "int", nullable: false),
                    MilitaryJobTitleRiaydhBankId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MilitaryJobTitleRiaydhBankMapping", x => new { x.MilitaryJobTitleId, x.MilitaryJobTitleRiaydhBankId });
                });

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "MilitaryJobTitleRiaydhBank",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "ملازم وملازم أول", "Lieutenant and First Lieutenan" },
                    { 2, 2, true, "نقيب", "Captain" },
                    { 3, 3, true, "رائد", "Major" },
                    { 4, 4, true, "مقدم", "Lieutenant Colonel" },
                    { 5, 5, true, "عقيد", "Colonel" },
                    { 6, 6, true, "عميد", "Brigadier General" },
                    { 7, 7, true, "لواء", "Major General" },
                    { 8, 8, true, "ملازم وملازم أول طيار", "Pilot - Lieut and First Lieut" },
                    { 9, 9, true, "نقيب - طيار", "Captain - Pilot" },
                    { 10, 10, true, "رائد - طيار", "Major - Pilot" },
                    { 11, 11, true, "مقدم - طيار", "Lieutenant Colonel - Pilot" },
                    { 12, 12, true, "عقيد - طيار", "Colonel - Pilot" },
                    { 13, 13, true, "عميد - طيار", "Brigadier General - Pilot" },
                    { 14, 14, true, "لواء - طيار", "Major General - Pilot" },
                    { 15, 15, true, "جندي وجندي أول", "Private and 1st private" },
                    { 16, 16, true, "عريف", "Corporal" },
                    { 17, 17, true, "مساعد رقيب", "Assistant Sergeant" },
                    { 18, 18, true, "رقيب ورقيب أول", "Sergeant and 1st Sergeant" }
                });

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "MilitaryJobTitleRiaydhBankMapping",
                columns: new[] { "MilitaryJobTitleId", "MilitaryJobTitleRiaydhBankId" },
                values: new object[,]
                {
                    { 1, 15 },
                    { 2, 15 },
                    { 3, 16 },
                    { 4, 17 },
                    { 5, 18 },
                    { 6, 18 },
                    { 7, 18 },
                    { 8, 1 },
                    { 9, 1 },
                    { 10, 2 },
                    { 11, 3 },
                    { 12, 4 },
                    { 13, 5 },
                    { 14, 6 },
                    { 15, 7 },
                    { 16, 7 },
                    { 17, 7 },
                    { 18, 8 },
                    { 19, 8 },
                    { 20, 9 },
                    { 21, 10 },
                    { 22, 11 },
                    { 23, 12 },
                    { 24, 13 }
                });

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "MilitaryJobTitleRiaydhBankMapping",
                columns: new[] { "MilitaryJobTitleId", "MilitaryJobTitleRiaydhBankId" },
                values: new object[] { 25, 14 });

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "MilitaryJobTitleRiaydhBankMapping",
                columns: new[] { "MilitaryJobTitleId", "MilitaryJobTitleRiaydhBankId" },
                values: new object[] { 26, 14 });

            migrationBuilder.InsertData(
                schema: "Lkp",
                table: "MilitaryJobTitleRiaydhBankMapping",
                columns: new[] { "MilitaryJobTitleId", "MilitaryJobTitleRiaydhBankId" },
                values: new object[] { 27, 14 });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MilitaryJobTitleRiaydhBank",
                schema: "Lkp");

            migrationBuilder.DropTable(
                name: "MilitaryJobTitleRiaydhBankMapping",
                schema: "Lkp");
        }
    }
}
