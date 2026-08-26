using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class MilitaryJobTitleTable : Migration
    {
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.CreateTable(
				name: "MilitaryJobTitle",
				schema: "Lkp",
				columns: table => new
				{
					Id = table.Column<int>(type: "int", nullable: false)
						.Annotation("SqlServer:Identity", "1, 1"),
					Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
					RetirementAge = table.Column<int>(type: "int", nullable: true),
					Code = table.Column<int>(type: "int", nullable: false),
					NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
					NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
					IsActive = table.Column<bool>(type: "bit", nullable: false)
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_MilitaryJobTitle", x => x.Id);
				});

			migrationBuilder.InsertData(
				schema: "Lkp",
				table: "MilitaryJobTitle",
				columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn", "RetirementAge", "Title" },
				values: new object[,]
				{
			{ 1, 1, true, "جندي", "Soldier", 44, "جندي" },
			{ 2, 2, true, "جندي أول", "First Soldier", 44, "جندي أول" },
			{ 3, 3, true, "عريف", "Corporal", 46, "عريف" },
			{ 4, 4, true, "وكيل رقيب", "Sergeant Deputy", 48, "وكيل رقيب" },
			{ 5, 5, true, "رقيب", "Sergeant", 50, "رقيب" },
			{ 6, 6, true, "رقيب أول", "First Sergeant", 50, "رقيب أول" },
			{ 7, 7, true, "رئيس رقباء", "Chief of Sergeants", 52, "رئيس رقباء" },
			{ 8, 8, true, "ملازم", "Lieutenant", 44, "ملازم" },
			{ 9, 9, true, "ملازم أول", "First Lieutenant", 44, "ملازم أول" },
			{ 10, 10, true, "نقيب", "Captain", 48, "نقيب" },
			{ 11, 11, true, "رائد", "Major", 50, "رائد" },
			{ 12, 12, true, "مقدم", "Lieutenant Colonel", 52, "مقدم" },
			{ 13, 13, true, "عقيد", "Colonel", 54, "عقيد" },
			{ 14, 14, true, "عميد", "Brigadier General", 56, "عميد" },
			{ 15, 15, true, "لواء", "Major General", 58, "لواء" },
			{ 16, 16, true, "فريق", "Lieutenant General", null, "فريق" },
			{ 17, 17, true, "فريق أول", "General", null, "فريق أول" },
			{ 18, 18, true, "ملازم - طيار", "Lieutenant - Pilot", 42, "ملازم - طيار" },
			{ 19, 19, true, "ملازم أول - طيار", "First Lieutenant - Pilot", 42, "ملازم أول - طيار" },
			{ 20, 20, true, "نقيب - طيار", "Captain - Pilot", 46, "نقيب - طيار" },
			{ 21, 21, true, "رائد - طيار", "Major - Pilot", 48, "رائد - طيار" },
			{ 22, 22, true, "مقدم - طيار", "Lieutenant Colonel - Pilot", 50, "مقدم - طيار" },
			{ 23, 23, true, "عقيد - طيار", "Colonel - Pilot", 52, "عقيد - طيار" },
			{ 24, 24, true, "عميد - طيار", "Brigadier General - Pilot", 54, "عميد - طيار" },
			{ 25, 25, true, "لواء - طيار", "Major General - Pilot", 56, "لواء - طيار" },
			{ 26, 26, true, "فريق - طيار", "Lieutenant General - Pilot", null, "فريق - طيار" },
			{ 27, 27, true, "فريق أول - طيار", "General - Pilot", null, "فريق أول - طيار" }
				});
		}

		protected override void Down(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.DropTable(
				name: "MilitaryJobTitle",
				schema: "Lkp");
		}
	}
}
