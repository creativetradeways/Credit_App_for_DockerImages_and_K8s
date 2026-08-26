using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class AddKeyForCreditAssessmentJobSector : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CreditAssessmentJobSector_CreditAssessment_CreditAssessmentId",
                schema: "Prv",
                table: "CreditAssessmentJobSector");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CreditAssessmentJobSector",
                schema: "Prv",
                table: "CreditAssessmentJobSector");

            migrationBuilder.DropIndex(
                name: "IX_CreditAssessmentJobSector_CreditAssessmentId",
                schema: "Prv",
                table: "CreditAssessmentJobSector");

            migrationBuilder.AlterColumn<long>(
                name: "CreditAssessmentId",
                schema: "Prv",
                table: "CreditAssessmentJobSector",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CreditAssessmentJobSector",
                schema: "Prv",
                table: "CreditAssessmentJobSector",
                columns: new[] { "CreditAssessmentId", "JobSectorId" });

            migrationBuilder.AddForeignKey(
                name: "FK_CreditAssessmentJobSector_CreditAssessment_CreditAssessmentId",
                schema: "Prv",
                table: "CreditAssessmentJobSector",
                column: "CreditAssessmentId",
                principalSchema: "Prv",
                principalTable: "CreditAssessment",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CreditAssessmentJobSector_CreditAssessment_CreditAssessmentId",
                schema: "Prv",
                table: "CreditAssessmentJobSector");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CreditAssessmentJobSector",
                schema: "Prv",
                table: "CreditAssessmentJobSector");

            migrationBuilder.AlterColumn<long>(
                name: "CreditAssessmentId",
                schema: "Prv",
                table: "CreditAssessmentJobSector",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CreditAssessmentJobSector",
                schema: "Prv",
                table: "CreditAssessmentJobSector",
                columns: new[] { "ProviderId", "JobSectorId" });

            migrationBuilder.CreateIndex(
                name: "IX_CreditAssessmentJobSector_CreditAssessmentId",
                schema: "Prv",
                table: "CreditAssessmentJobSector",
                column: "CreditAssessmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_CreditAssessmentJobSector_CreditAssessment_CreditAssessmentId",
                schema: "Prv",
                table: "CreditAssessmentJobSector",
                column: "CreditAssessmentId",
                principalSchema: "Prv",
                principalTable: "CreditAssessment",
                principalColumn: "Id");
        }
    }
}
