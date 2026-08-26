using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class blacklistRequestId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "BlackListServiceRequestId",
                schema: "Inq",
                table: "InquiryRequest",
                type: "bigint",
                nullable: true);

     
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BlackListServiceRequestId",
                schema: "Inq",
                table: "InquiryRequest");

         
        }
    }
}
