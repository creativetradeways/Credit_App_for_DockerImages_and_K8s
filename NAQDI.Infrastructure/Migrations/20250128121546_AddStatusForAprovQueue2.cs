using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class AddStatusForAprovQueue2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Status",
                schema: "Aprv",
                table: "ApprovementQueue",
                newName: "RequestStatus");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RequestStatus",
                schema: "Aprv",
                table: "ApprovementQueue",
                newName: "Status");
        }
    }
}
