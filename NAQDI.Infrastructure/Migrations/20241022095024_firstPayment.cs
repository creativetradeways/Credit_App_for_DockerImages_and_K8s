using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class firstPayment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "FirstPayment",
                schema: "Aprv",
                table: "FinalApprovalResponse",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "FirstPayment",
                schema: "Aprv",
                table: "FinalApprovalResponse",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

        }
    }
}
