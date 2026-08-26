using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class AddMilJobTitleColToCalSettings : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<int>(
            //    name: "MilitaryJobTitleId",
            //    schema: "Prv",
            //    table: "RacCriteria",
            //    type: "int",
            //    nullable: false,
            //    defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "MilitaryJobTitleId",
                schema: "Prv",
                table: "CalculatorSettings",
                type: "int",
                nullable: true);

            //migrationBuilder.CreateIndex(
            //    name: "IX_RacCriteria_MilitaryJobTitleId",
            //    schema: "Prv",
            //    table: "RacCriteria",
            //    column: "MilitaryJobTitleId");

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

            //migrationBuilder.AddForeignKey(
            //    name: "FK_RacCriteria_MilitaryJobTitle_MilitaryJobTitleId",
            //    schema: "Prv",
            //    table: "RacCriteria",
            //    column: "MilitaryJobTitleId",
            //    principalSchema: "Lkp",
            //    principalTable: "MilitaryJobTitle",
            //    principalColumn: "Id",
            //    onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CalculatorSettings_MilitaryJobTitle_MilitaryJobTitleId",
                schema: "Prv",
                table: "CalculatorSettings");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_RacCriteria_MilitaryJobTitle_MilitaryJobTitleId",
            //    schema: "Prv",
            //    table: "RacCriteria");

            //migrationBuilder.DropIndex(
            //    name: "IX_RacCriteria_MilitaryJobTitleId",
            //    schema: "Prv",
            //    table: "RacCriteria");

            migrationBuilder.DropIndex(
                name: "IX_CalculatorSettings_MilitaryJobTitleId",
                schema: "Prv",
                table: "CalculatorSettings");

            //migrationBuilder.DropColumn(
            //    name: "MilitaryJobTitleId",
            //    schema: "Prv",
            //    table: "RacCriteria");

            migrationBuilder.DropColumn(
                name: "MilitaryJobTitleId",
                schema: "Prv",
                table: "CalculatorSettings");
        }
    }
}
