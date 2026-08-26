using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class simahMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "SimahClientId",
                schema: "Fnd",
                table: "FundingRequest",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

          
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SimahClientId",
                schema: "Fnd",
                table: "FundingRequest");

         
        }
    }
}
