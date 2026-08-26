using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class creditAssessmentMinMaxLoan : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxLoanAmount",
                schema: "Prv",
                table: "CreditAssessment");

            migrationBuilder.DropColumn(
                name: "MinLoanAmount",
                schema: "Prv",
                table: "CreditAssessment");

     
        }
    }
}
