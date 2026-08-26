using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.CreditCard.Infrastructure.Migrations
{
    public partial class CreditCardTypeNull : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_CreditCardsProduct_CreditCardsProductTypeId",
                table: "InquiryRequest");

            migrationBuilder.AlterColumn<int>(
                name: "CreditCardsProductTypeId",
                table: "InquiryRequest",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "CreditCardsProductTypeId",
                table: "FundingResponse",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_FundingResponse_CreditCardsProductTypeId",
                table: "FundingResponse",
                column: "CreditCardsProductTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_FundingResponse_CreditCardsProduct_CreditCardsProductTypeId",
                table: "FundingResponse",
                column: "CreditCardsProductTypeId",
                principalTable: "CreditCardsProduct",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_CreditCardsProduct_CreditCardsProductTypeId",
                table: "InquiryRequest",
                column: "CreditCardsProductTypeId",
                principalTable: "CreditCardsProduct",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FundingResponse_CreditCardsProduct_CreditCardsProductTypeId",
                table: "FundingResponse");

            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_CreditCardsProduct_CreditCardsProductTypeId",
                table: "InquiryRequest");

            migrationBuilder.DropIndex(
                name: "IX_FundingResponse_CreditCardsProductTypeId",
                table: "FundingResponse");

            migrationBuilder.DropColumn(
                name: "CreditCardsProductTypeId",
                table: "FundingResponse");

            migrationBuilder.AlterColumn<int>(
                name: "CreditCardsProductTypeId",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_CreditCardsProduct_CreditCardsProductTypeId",
                table: "InquiryRequest",
                column: "CreditCardsProductTypeId",
                principalTable: "CreditCardsProduct",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
