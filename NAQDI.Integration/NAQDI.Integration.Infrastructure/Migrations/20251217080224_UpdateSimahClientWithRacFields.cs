using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Integration.Infrastructure.Migrations
{
    public partial class UpdateSimahClientWithRacFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "BouncedChequesOutstandingBalance",
                schema: "Intg",
                table: "SimahClient",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CourtCasesCount",
                schema: "Intg",
                table: "SimahClient",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CourtCasesOutstandingBalance",
                schema: "Intg",
                table: "SimahClient",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CurrentDelinquentBalance",
                schema: "Intg",
                table: "SimahClient",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DelinquencyBucket1Count",
                schema: "Intg",
                table: "SimahClient",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DelinquencyBucket2Count",
                schema: "Intg",
                table: "SimahClient",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DelinquencyBucket3Count",
                schema: "Intg",
                table: "SimahClient",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DelinquencyBucket4PlusCount",
                schema: "Intg",
                table: "SimahClient",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReturnedChequesCount",
                schema: "Intg",
                table: "SimahClient",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ScoreDate",
                schema: "Intg",
                table: "SimahClient",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "WriteOffAmount",
                schema: "Intg",
                table: "SimahClient",
                type: "decimal(18,2)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BouncedChequesOutstandingBalance",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "CourtCasesCount",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "CourtCasesOutstandingBalance",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "CurrentDelinquentBalance",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "DelinquencyBucket1Count",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "DelinquencyBucket2Count",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "DelinquencyBucket3Count",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "DelinquencyBucket4PlusCount",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "ReturnedChequesCount",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "ScoreDate",
                schema: "Intg",
                table: "SimahClient");

            migrationBuilder.DropColumn(
                name: "WriteOffAmount",
                schema: "Intg",
                table: "SimahClient");
        }
    }
}
