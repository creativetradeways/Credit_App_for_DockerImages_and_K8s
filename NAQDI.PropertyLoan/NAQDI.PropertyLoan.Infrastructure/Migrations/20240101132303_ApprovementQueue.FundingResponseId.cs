using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.PropertyLoan.Infrastructure.Migrations
{
    public partial class ApprovementQueueFundingResponseId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "FundingResponseId",
                table: "ApprovementQueue",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_ApprovementQueue_FundingResponseId",
                table: "ApprovementQueue",
                column: "FundingResponseId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovementQueue_FundingResponse_FundingResponseId",
                table: "ApprovementQueue",
                column: "FundingResponseId",
                principalTable: "FundingResponse",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApprovementQueue_FundingResponse_FundingResponseId",
                table: "ApprovementQueue");

            migrationBuilder.DropIndex(
                name: "IX_ApprovementQueue_FundingResponseId",
                table: "ApprovementQueue");

            migrationBuilder.DropColumn(
                name: "FundingResponseId",
                table: "ApprovementQueue");
        }
    }
}
