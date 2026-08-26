using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.PropertyLoan.Infrastructure.Migrations
{
    public partial class initInquiryBlackListServiceRequestId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "BlackListServiceRequestId",
                table: "InitInquiry",
                type: "bigint",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BlackListServiceRequestId",
                table: "InitInquiry");
        }
    }
}
