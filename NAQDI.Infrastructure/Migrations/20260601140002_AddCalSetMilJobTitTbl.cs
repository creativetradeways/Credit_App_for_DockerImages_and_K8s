using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class AddCalSetMilJobTitTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CalculatorSettings_MilitaryJobTitle_MilitaryJobTitleId",
                schema: "Prv",
                table: "CalculatorSettings");

            migrationBuilder.DropIndex(
                name: "IX_CalculatorSettings_MilitaryJobTitleId",
                schema: "Prv",
                table: "CalculatorSettings");

            migrationBuilder.DropColumn(
                name: "MilitaryJobTitleId",
                schema: "Prv",
                table: "CalculatorSettings");


            migrationBuilder.CreateTable(
                name: "CalculatorSettingsMilitaryJobTitles",
                schema: "Prv",
                columns: table => new
                {
                    CalculatorSettingId = table.Column<long>(type: "bigint", nullable: false),
                    MilitaryJobTitleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CalculatorSettingsMilitaryJobTitles", x => new { x.CalculatorSettingId, x.MilitaryJobTitleId });
                    table.ForeignKey(
                        name: "FK_CalculatorSettingsMilitaryJobTitles_CalculatorSettings_CalculatorSettingId",
                        column: x => x.CalculatorSettingId,
                        principalSchema: "Prv",
                        principalTable: "CalculatorSettings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CalculatorSettingsMilitaryJobTitles_MilitaryJobTitle_MilitaryJobTitleId",
                        column: x => x.MilitaryJobTitleId,
                        principalSchema: "Lkp",
                        principalTable: "MilitaryJobTitle",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CalculatorSettingsMilitaryJobTitles_MilitaryJobTitleId",
                schema: "Prv",
                table: "CalculatorSettingsMilitaryJobTitles",
                column: "MilitaryJobTitleId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MilitaryJobTitleId",
                schema: "Prv",
                table: "CalculatorSettings",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CalculatorSettings_MilitaryJobTitleId",
                schema: "Prv",
                table: "CalculatorSettings",
                column: "MilitaryJobTitleId");

            migrationBuilder.AddForeignKey(
                name: "FK_CalculatorSettings_MilitaryJobTitle_MilitaryJobTitleId",
                schema: "Prv",
                table: "CalculatorSettings",
                column: "MilitaryJobTitleId",
                principalSchema: "Lkp",
                principalTable: "MilitaryJobTitle",
                principalColumn: "Id");

            migrationBuilder.DropTable(
                name: "CalculatorSettingsMilitaryJobTitles",
                schema: "Prv");
        }
    }
}
