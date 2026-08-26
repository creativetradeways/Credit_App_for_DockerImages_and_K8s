using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class fixes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("delete from prv.CreditAssessmentJobSector");
            migrationBuilder.Sql("delete from prv.CreditAssessment");

            migrationBuilder.DropForeignKey(
                name: "FK_CreditAssessment_Provider_ProviderId1",
                schema: "Prv",
                table: "CreditAssessment");

            migrationBuilder.DropForeignKey(
                name: "FK_CreditAssessmentJobSector_Provider_ProviderId1",
                schema: "Prv",
                table: "CreditAssessmentJobSector");

            migrationBuilder.DropIndex(
                name: "IX_CreditAssessmentJobSector_ProviderId1",
                schema: "Prv",
                table: "CreditAssessmentJobSector");

            migrationBuilder.DropIndex(
                name: "IX_CreditAssessment_ProviderId1",
                schema: "Prv",
                table: "CreditAssessment");

            migrationBuilder.DropColumn(
                name: "ProviderId",
                schema: "Prv",
                table: "CreditAssessmentJobSector");

            migrationBuilder.DropColumn(
                name: "ProviderId1",
                schema: "Prv",
                table: "CreditAssessmentJobSector");

            migrationBuilder.DropColumn(
                name: "DPR",
                schema: "Prv",
                table: "CreditAssessment");

            migrationBuilder.DropColumn(
                name: "MaxLoanAmount",
                schema: "Prv",
                table: "CreditAssessment");

            migrationBuilder.DropColumn(
                name: "MinLoanAmount",
                schema: "Prv",
                table: "CreditAssessment");

            migrationBuilder.DropColumn(
                name: "ProviderId1",
                schema: "Prv",
                table: "CreditAssessment");

            migrationBuilder.AlterColumn<long>(
                name: "ProviderId",
                schema: "Prv",
                table: "CreditAssessment",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                schema: "Prp",
                table: "AqarProvider",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreateDate",
                value: new DateTime(2025, 2, 9, 18, 6, 21, 665, DateTimeKind.Local).AddTicks(5954));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreateDate",
                value: new DateTime(2025, 2, 9, 18, 6, 21, 665, DateTimeKind.Local).AddTicks(6031));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreateDate",
                value: new DateTime(2025, 2, 9, 18, 6, 21, 665, DateTimeKind.Local).AddTicks(6105));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreateDate",
                value: new DateTime(2025, 2, 9, 18, 6, 21, 665, DateTimeKind.Local).AddTicks(6119));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 4L,
                column: "CreateDate",
                value: new DateTime(2025, 2, 9, 18, 6, 21, 665, DateTimeKind.Local).AddTicks(6131));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 5L,
                column: "CreateDate",
                value: new DateTime(2025, 2, 9, 18, 6, 21, 665, DateTimeKind.Local).AddTicks(6182));

            migrationBuilder.CreateIndex(
                name: "IX_CreditAssessment_ProviderId",
                schema: "Prv",
                table: "CreditAssessment",
                column: "ProviderId");

            migrationBuilder.AddForeignKey(
                name: "FK_CreditAssessment_Provider_ProviderId",
                schema: "Prv",
                table: "CreditAssessment",
                column: "ProviderId",
                principalSchema: "Prv",
                principalTable: "Provider",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CreditAssessment_Provider_ProviderId",
                schema: "Prv",
                table: "CreditAssessment");

            migrationBuilder.DropIndex(
                name: "IX_CreditAssessment_ProviderId",
                schema: "Prv",
                table: "CreditAssessment");

            migrationBuilder.AddColumn<int>(
                name: "ProviderId",
                schema: "Prv",
                table: "CreditAssessmentJobSector",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<long>(
                name: "ProviderId1",
                schema: "Prv",
                table: "CreditAssessmentJobSector",
                type: "bigint",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ProviderId",
                schema: "Prv",
                table: "CreditAssessment",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<decimal>(
                name: "DPR",
                schema: "Prv",
                table: "CreditAssessment",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MaxLoanAmount",
                schema: "Prv",
                table: "CreditAssessment",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MinLoanAmount",
                schema: "Prv",
                table: "CreditAssessment",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<long>(
                name: "ProviderId1",
                schema: "Prv",
                table: "CreditAssessment",
                type: "bigint",
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "Prp",
                table: "AqarProvider",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreateDate",
                value: new DateTime(2025, 2, 9, 15, 40, 15, 18, DateTimeKind.Local).AddTicks(2524));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreateDate",
                value: new DateTime(2025, 2, 9, 15, 40, 15, 18, DateTimeKind.Local).AddTicks(2602));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreateDate",
                value: new DateTime(2025, 2, 9, 15, 40, 15, 18, DateTimeKind.Local).AddTicks(2648));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreateDate",
                value: new DateTime(2025, 2, 9, 15, 40, 15, 18, DateTimeKind.Local).AddTicks(2663));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 4L,
                column: "CreateDate",
                value: new DateTime(2025, 2, 9, 15, 40, 15, 18, DateTimeKind.Local).AddTicks(2701));

            migrationBuilder.UpdateData(
                schema: "Prv",
                table: "Provider",
                keyColumn: "Id",
                keyValue: 5L,
                column: "CreateDate",
                value: new DateTime(2025, 2, 9, 15, 40, 15, 18, DateTimeKind.Local).AddTicks(2712));

            migrationBuilder.CreateIndex(
                name: "IX_CreditAssessmentJobSector_ProviderId1",
                schema: "Prv",
                table: "CreditAssessmentJobSector",
                column: "ProviderId1");

            migrationBuilder.CreateIndex(
                name: "IX_CreditAssessment_ProviderId1",
                schema: "Prv",
                table: "CreditAssessment",
                column: "ProviderId1");

            migrationBuilder.AddForeignKey(
                name: "FK_CreditAssessment_Provider_ProviderId1",
                schema: "Prv",
                table: "CreditAssessment",
                column: "ProviderId1",
                principalSchema: "Prv",
                principalTable: "Provider",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CreditAssessmentJobSector_Provider_ProviderId1",
                schema: "Prv",
                table: "CreditAssessmentJobSector",
                column: "ProviderId1",
                principalSchema: "Prv",
                principalTable: "Provider",
                principalColumn: "Id");
        }
    }
}
