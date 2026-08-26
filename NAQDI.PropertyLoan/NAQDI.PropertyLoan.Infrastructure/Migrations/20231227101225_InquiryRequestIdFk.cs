using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.PropertyLoan.Infrastructure.Migrations
{
    public partial class InquiryRequestIdFk : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "InquiryRequestId",
                table: "InitialFundingRequest",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_InitialFundingRequest_InquiryRequestId",
                table: "InitialFundingRequest",
                column: "InquiryRequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_InitialFundingRequest_InquiryRequest_InquiryRequestId",
                table: "InitialFundingRequest",
                column: "InquiryRequestId",
                principalTable: "InquiryRequest",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InitialFundingRequest_InquiryRequest_InquiryRequestId",
                table: "InitialFundingRequest");

            migrationBuilder.DropIndex(
                name: "IX_InitialFundingRequest_InquiryRequestId",
                table: "InitialFundingRequest");

            migrationBuilder.DropColumn(
                name: "InquiryRequestId",
                table: "InitialFundingRequest");
        }
    }
}
