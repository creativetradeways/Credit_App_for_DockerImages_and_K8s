using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class ClientIdTypeId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ClientIdTypeId",
                schema: "Prv",
                table: "CreditAssessment",
                type: "int",
                nullable: false,
                defaultValue: 0);

        
            migrationBuilder.CreateIndex(
                name: "IX_CreditAssessment_ClientIdTypeId",
                schema: "Prv",
                table: "CreditAssessment",
                column: "ClientIdTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_CreditAssessment_ClientIdType_ClientIdTypeId",
                schema: "Prv",
                table: "CreditAssessment",
                column: "ClientIdTypeId",
                principalSchema: "Lkp",
                principalTable: "ClientIdType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CreditAssessment_ClientIdType_ClientIdTypeId",
                schema: "Prv",
                table: "CreditAssessment");

            migrationBuilder.DropIndex(
                name: "IX_CreditAssessment_ClientIdTypeId",
                schema: "Prv",
                table: "CreditAssessment");

            migrationBuilder.DropColumn(
                name: "ClientIdTypeId",
                schema: "Prv",
                table: "CreditAssessment");

         }
    }
}
