using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Auth.Infrastructure.Migrations
{
    public partial class addTicketTypeToTicket : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TicketTypeId",
                table: "UserTickets",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserTickets_TicketTypeId",
                table: "UserTickets",
                column: "TicketTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserTickets_TicketTypes_TicketTypeId",
                table: "UserTickets",
                column: "TicketTypeId",
                principalTable: "TicketTypes",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserTickets_TicketTypes_TicketTypeId",
                table: "UserTickets");

            migrationBuilder.DropIndex(
                name: "IX_UserTickets_TicketTypeId",
                table: "UserTickets");

            migrationBuilder.DropColumn(
                name: "TicketTypeId",
                table: "UserTickets");
        }
    }
}
