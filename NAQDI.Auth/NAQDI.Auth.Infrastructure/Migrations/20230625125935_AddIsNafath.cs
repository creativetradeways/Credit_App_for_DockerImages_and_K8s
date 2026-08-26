using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Auth.Infrastructure.Migrations
{
    public partial class AddIsNafath : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsNafath",
                table: "Notifications",
                type: "bit",
                nullable: false,
                defaultValue: false);

            //migrationBuilder.CreateTable(
            //    name: "NafathRequest",
            //    columns: table => new
            //    {
            //        Id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        CreateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
            //        CreateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
            //        UpdateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
            //        UpdateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
            //        CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        NationalId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
            //        Service = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        RequestId = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        TransId = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        Random = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        Token = table.Column<string>(type: "nvarchar(max)", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_NafathRequest", x => x.Id);
            //    });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropTable(
            //    name: "NafathRequest");

            migrationBuilder.DropColumn(
                name: "IsNafath",
                table: "Notifications");
        }
    }
}
