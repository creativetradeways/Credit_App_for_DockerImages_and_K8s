using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Integration.Infrastructure.Migrations
{
    public partial class telecomOutstanding : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "TelecomOutstading",
                schema: "Intg",
                table: "SimahClient",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TelecomOutstading",
                schema: "Intg",
                table: "SimahClient");
        }
    }
}
