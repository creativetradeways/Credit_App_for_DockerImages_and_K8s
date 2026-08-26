using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class MakeCreditCardsProductTypeIdNull : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FundingResponse_CreditCardsProduct_CreditCardsProductTypeId",
                schema: "Fnd",
                table: "FundingResponse");

            migrationBuilder.AlterColumn<int>(
                name: "CreditCardsProductTypeId",
                schema: "Fnd",
                table: "FundingResponse",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_FundingResponse_CreditCardsProduct_CreditCardsProductTypeId",
                schema: "Fnd",
                table: "FundingResponse",
                column: "CreditCardsProductTypeId",
                principalSchema: "LkpCrd",
                principalTable: "CreditCardsProduct",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FundingResponse_CreditCardsProduct_CreditCardsProductTypeId",
                schema: "Fnd",
                table: "FundingResponse");

            migrationBuilder.AlterColumn<int>(
                name: "CreditCardsProductTypeId",
                schema: "Fnd",
                table: "FundingResponse",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_FundingResponse_CreditCardsProduct_CreditCardsProductTypeId",
                schema: "Fnd",
                table: "FundingResponse",
                column: "CreditCardsProductTypeId",
                principalSchema: "LkpCrd",
                principalTable: "CreditCardsProduct",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
