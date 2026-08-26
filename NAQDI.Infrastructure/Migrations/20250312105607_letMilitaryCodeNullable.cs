using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class letMilitaryCodeNullable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_MilitaryJobTitle_MilitaryRankCode",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.AlterColumn<int>(
                name: "MilitaryRankCode",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_MilitaryJobTitle_MilitaryRankCode",
                schema: "Inq",
                table: "InquiryRequest",
                column: "MilitaryRankCode",
                principalSchema: "Lkp",
                principalTable: "MilitaryJobTitle",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InquiryRequest_MilitaryJobTitle_MilitaryRankCode",
                schema: "Inq",
                table: "InquiryRequest");

            migrationBuilder.AlterColumn<int>(
                name: "MilitaryRankCode",
                schema: "Inq",
                table: "InquiryRequest",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_InquiryRequest_MilitaryJobTitle_MilitaryRankCode",
                schema: "Inq",
                table: "InquiryRequest",
                column: "MilitaryRankCode",
                principalSchema: "Lkp",
                principalTable: "MilitaryJobTitle",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
