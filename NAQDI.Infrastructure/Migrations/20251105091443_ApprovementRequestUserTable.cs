using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class ApprovementRequestUserTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ApprovementRequestUser",
                schema: "Aprv",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    CreateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    UpdateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    UpdateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    ProviderId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovementQueueId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprovementRequestUser", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApprovementRequestUser_ApprovementQueue_ApprovementQueueId",
                        column: x => x.ApprovementQueueId,
                        principalSchema: "Aprv",
                        principalTable: "ApprovementQueue",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ApprovementRequestUser_Provider_ProviderId",
                        column: x => x.ProviderId,
                        principalSchema: "Prv",
                        principalTable: "Provider",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApprovementRequestUser_ApprovementQueueId",
                schema: "Aprv",
                table: "ApprovementRequestUser",
                column: "ApprovementQueueId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovementRequestUser_ProviderId",
                schema: "Aprv",
                table: "ApprovementRequestUser",
                column: "ProviderId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApprovementRequestUser",
                schema: "Aprv");
        }
    }
}
