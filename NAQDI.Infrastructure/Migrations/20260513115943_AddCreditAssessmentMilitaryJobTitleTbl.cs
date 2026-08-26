using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class AddCreditAssessmentMilitaryJobTitleTbl : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CreditAssessmentMilitaryJobTitles",
                schema: "Prv",
                columns: table => new
                {
                    MilitaryJobTitleId = table.Column<int>(type: "int", nullable: false),
                    CreditAssessmentId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreditAssessmentMilitaryJobTitles", x => new { x.CreditAssessmentId, x.MilitaryJobTitleId });
                    table.ForeignKey(
                        name: "FK_CreditAssessmentMilitaryJobTitles_CreditAssessment_CreditAssessmentId",
                        column: x => x.CreditAssessmentId,
                        principalSchema: "Prv",
                        principalTable: "CreditAssessment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CreditAssessmentMilitaryJobTitles_MilitaryJobTitle_MilitaryJobTitleId",
                        column: x => x.MilitaryJobTitleId,
                        principalSchema: "Lkp",
                        principalTable: "MilitaryJobTitle",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CreditAssessmentMilitaryJobTitles_MilitaryJobTitleId",
                schema: "Prv",
                table: "CreditAssessmentMilitaryJobTitles",
                column: "MilitaryJobTitleId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CreditAssessmentMilitaryJobTitles",
                schema: "Prv");
        }
    }
}
