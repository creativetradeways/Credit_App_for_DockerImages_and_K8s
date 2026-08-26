using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Auth.Infrastructure.Migrations
{
    public partial class AddIdexpirydate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IdExpirationDate",
                table: "YakeenClient",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IdExpirationDate",
                table: "YakeenClient");
        }
    }
}
