using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class addFieldMinSimahScoreAccepted : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "MinSimahScoreAccepted",
                schema: "Prv",
                table: "UserCreditAssessment",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MinSimahScoreAccepted",
                schema: "Prv",
                table: "UserCreditAssessment");
        }
    }
}
