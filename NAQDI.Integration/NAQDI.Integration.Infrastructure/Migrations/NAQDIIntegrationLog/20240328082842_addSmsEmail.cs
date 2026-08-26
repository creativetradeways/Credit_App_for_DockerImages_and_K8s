using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Integration.Infrastructure.Migrations.NAQDIIntegrationLog
{
    public partial class addSmsEmail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.CreateTable(
            //    name: "SMSIntegrations",
            //    columns: table => new
            //    {
            //        Id = table.Column<long>(type: "bigint", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        Request = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        Response = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        ClientId = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        SMSMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        SMSProvider = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        ServiceURL = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        Module = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        Method = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        QueryString = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        Input = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        CreateUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        ServerIP = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        Channel = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        UserIP = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        ServiceResponseTimeInSeconds = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        ErrorCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        ErrorDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        InnerException = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        UserAgent = table.Column<string>(type: "nvarchar(max)", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_SMSIntegrations", x => x.Id);
            //    });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropTable(
            //    name: "SMSIntegrations");
        }
    }
}
