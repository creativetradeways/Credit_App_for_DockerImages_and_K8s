using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class creditAssessment2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Provider_ProviderType_ProviderTypeId",
                schema: "Prv",
                table: "Provider");

            migrationBuilder.AddColumn<string>(
                name: "DateOfBirth",
                table: "User",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ProviderTypeId",
                schema: "Prv",
                table: "Provider",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "IsGovernment",
                schema: "Lkp",
                table: "JobSector",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<long>(
                name: "CreditAssessmentId",
                schema: "Prv",
                table: "CreditAssessmentJobSector",
                type: "bigint",
                nullable: true);

          
            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 1,
                column: "IsGovernment",
                value: true);

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 4,
                column: "IsGovernment",
                value: true);

            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "IsActive", "IsGovernment" },
                values: new object[] { false, true });

      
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

            migrationBuilder.AddForeignKey(
                name: "FK_Provider_ProviderType_ProviderTypeId",
                schema: "Prv",
                table: "Provider",
                column: "ProviderTypeId",
                principalSchema: "Prv",
                principalTable: "ProviderType",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CreditAssessmentJobSector_CreditAssessment_CreditAssessmentId",
                schema: "Prv",
                table: "CreditAssessmentJobSector");

            migrationBuilder.DropForeignKey(
                name: "FK_Provider_ProviderType_ProviderTypeId",
                schema: "Prv",
                table: "Provider");

            migrationBuilder.DropIndex(
                name: "IX_CreditAssessmentJobSector_CreditAssessmentId",
                schema: "Prv",
                table: "CreditAssessmentJobSector");

            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                table: "User");

            migrationBuilder.DropColumn(
                name: "IsGovernment",
                schema: "Lkp",
                table: "JobSector");

            migrationBuilder.DropColumn(
                name: "CreditAssessmentId",
                schema: "Prv",
                table: "CreditAssessmentJobSector");

            migrationBuilder.AlterColumn<int>(
                name: "ProviderTypeId",
                schema: "Prv",
                table: "Provider",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

          
            migrationBuilder.UpdateData(
                schema: "Lkp",
                table: "JobSector",
                keyColumn: "Id",
                keyValue: 9,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 1L,
                columns: new[] { "CreateDate", "ProviderTypeId" },
                values: new object[] { new DateTime(2025, 1, 15, 14, 44, 19, 659, DateTimeKind.Local).AddTicks(4783), 0 });

       

            migrationBuilder.AddForeignKey(
                name: "FK_Provider_ProviderType_ProviderTypeId",
                schema: "Prv",
                table: "Provider",
                column: "ProviderTypeId",
                principalSchema: "Prv",
                principalTable: "ProviderType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
