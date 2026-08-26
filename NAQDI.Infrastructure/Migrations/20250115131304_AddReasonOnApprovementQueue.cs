using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class AddReasonOnApprovementQueue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Intg");

            migrationBuilder.AddColumn<string>(
                name: "ReasonOfDecision",
                schema: "Aprv",
                table: "ApprovementQueue",
                type: "nvarchar(max)",
                nullable: true);

           

          
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
           

            migrationBuilder.DropColumn(
                name: "ReasonOfDecision",
                schema: "Aprv",
                table: "ApprovementQueue");

          
        }
    }
}
