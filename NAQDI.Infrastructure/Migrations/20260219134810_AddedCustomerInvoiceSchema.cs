using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class AddedCustomerInvoiceSchema : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<string>(
            //    name: "DateOfJoining",
            //    schema: "Intg",
            //    table: "DakhleeClient",
            //    type: "nvarchar(max)",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "EstablishmentActivity",
            //    schema: "Intg",
            //    table: "DakhleeClient",
            //    type: "nvarchar(max)",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "SalaryStartingDate",
            //    schema: "Intg",
            //    table: "DakhleeClient",
            //    type: "nvarchar(max)",
            //    nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
            //    name: "DateOfJoining",
            //    schema: "Intg",
            //    table: "DakhleeClient");

            //migrationBuilder.DropColumn(
            //    name: "EstablishmentActivity",
            //    schema: "Intg",
            //    table: "DakhleeClient");

            //migrationBuilder.DropColumn(
            //    name: "SalaryStartingDate",
            //    schema: "Intg",
            //    table: "DakhleeClient");
        }
    }
}
