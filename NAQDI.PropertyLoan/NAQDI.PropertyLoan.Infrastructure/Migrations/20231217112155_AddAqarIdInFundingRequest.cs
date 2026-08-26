using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.PropertyLoan.Infrastructure.Migrations
{
    public partial class AddAqarIdInFundingRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "AqarDetailId",
                table: "FundingRequest",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FundingRequest_AqarDetailId",
                table: "FundingRequest",
                column: "AqarDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_FundingRequest_AqarDetail_AqarDetailId",
                table: "FundingRequest",
                column: "AqarDetailId",
                principalTable: "AqarDetail",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FundingRequest_AqarDetail_AqarDetailId",
                table: "FundingRequest");

            migrationBuilder.DropIndex(
                name: "IX_FundingRequest_AqarDetailId",
                table: "FundingRequest");

            migrationBuilder.DropColumn(
                name: "AqarDetailId",
                table: "FundingRequest");
        }
    }
}
