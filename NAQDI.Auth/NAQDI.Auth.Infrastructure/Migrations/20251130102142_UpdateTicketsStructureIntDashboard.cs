using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Auth.Infrastructure.Migrations
{
    public partial class UpdateTicketsStructureIntDashboard : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Status",
                table: "UserTickets",
                newName: "ProductTypeId");

            migrationBuilder.AddColumn<int>(
                name: "AssignedDepartmentId",
                table: "UserTickets",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssignedManagerId",
                table: "UserTickets",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssignedUserId",
                table: "UserTickets",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TicketPriorityId",
                table: "UserTickets",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TicketSourceId",
                table: "UserTickets",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TicketStatusId",
                table: "UserTickets",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "AspNetUsers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserTicketPriority",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTicketPriority", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserTicketSource",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTicketSource", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserTicketStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTicketStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ClientId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClientDateOfBirth = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LastSuccessLogin = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PartialyDeleteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PartialyDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastLoggedInCountry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsBlocked = table.Column<bool>(type: "bit", nullable: false),
                    BlockDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserTypeId = table.Column<int>(type: "int", nullable: false),
                    ProviderId = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProviderUserIsActivated = table.Column<bool>(type: "bit", nullable: true),
                    ProviderUserActivationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AdminUserIsActivated = table.Column<bool>(type: "bit", nullable: true),
                    AdminUserActivationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DepartmentId = table.Column<int>(type: "int", nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Users_UserType_UserTypeId",
                        column: x => x.UserTypeId,
                        principalTable: "UserType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "CreateDate",
                value: new DateTime(2025, 11, 30, 13, 21, 42, 560, DateTimeKind.Local).AddTicks(697));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "CreateDate",
                value: new DateTime(2025, 11, 30, 13, 21, 42, 560, DateTimeKind.Local).AddTicks(716));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "CreateDate",
                value: new DateTime(2025, 11, 30, 13, 21, 42, 560, DateTimeKind.Local).AddTicks(720));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "CreateDate",
                value: new DateTime(2025, 11, 30, 13, 21, 42, 560, DateTimeKind.Local).AddTicks(724));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "CreateDate",
                value: new DateTime(2025, 11, 30, 13, 21, 42, 560, DateTimeKind.Local).AddTicks(734));

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 101, true, "قسم الإدارة", "Administrator Department" },
                    { 2, 102, true, "قسم تطوير الأعمال", "Business Development Department" },
                    { 3, 103, true, "قسم المالية", "Finance Department" },
                    { 4, 104, true, "قسم خدمة العملاء", "Customer Service Department" },
                    { 5, 105, true, "القسم الفني", "Technical Department" },
                    { 6, 106, true, "قسم ضمان الجودة", "Quality Assurance Department" }
                });

            migrationBuilder.InsertData(
                table: "UserTicketPriority",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "منخفض", "Low" },
                    { 2, 2, true, "متوسط", "Medium" },
                    { 3, 3, true, "عالي", "High" }
                });

            migrationBuilder.InsertData(
                table: "UserTicketSource",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 201, true, "تطبيق", "App" },
                    { 2, 202, true, "داخلي", "Internal" },
                    { 3, 203, true, "بوابة الويب", "Web" }
                });

            migrationBuilder.InsertData(
                table: "UserTicketStatus",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "مفتوح", "Opened" },
                    { 2, 2, true, "مخصص", "Assigned" },
                    { 3, 3, true, "قيد التنفيذ", "In Progress" },
                    { 4, 4, true, "قيد المراجعة", "Pending Review" },
                    { 5, 5, true, "تم الحل", "Resolved" },
                    { 6, 6, true, "مغلق", "Closed" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserTickets_AssignedDepartmentId",
                table: "UserTickets",
                column: "AssignedDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_UserTickets_AssignedManagerId",
                table: "UserTickets",
                column: "AssignedManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_UserTickets_AssignedUserId",
                table: "UserTickets",
                column: "AssignedUserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserTickets_TicketPriorityId",
                table: "UserTickets",
                column: "TicketPriorityId");

            migrationBuilder.CreateIndex(
                name: "IX_UserTickets_TicketSourceId",
                table: "UserTickets",
                column: "TicketSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_UserTickets_TicketStatusId",
                table: "UserTickets",
                column: "TicketStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_DepartmentId",
                table: "AspNetUsers",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_DepartmentId",
                table: "Users",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserTypeId",
                table: "Users",
                column: "UserTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Departments_DepartmentId",
                table: "AspNetUsers",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserTickets_AspNetUsers_AssignedManagerId",
                table: "UserTickets",
                column: "AssignedManagerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserTickets_AspNetUsers_AssignedUserId",
                table: "UserTickets",
                column: "AssignedUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserTickets_Departments_AssignedDepartmentId",
                table: "UserTickets",
                column: "AssignedDepartmentId",
                principalTable: "Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserTickets_UserTicketPriority_TicketPriorityId",
                table: "UserTickets",
                column: "TicketPriorityId",
                principalTable: "UserTicketPriority",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserTickets_UserTicketSource_TicketSourceId",
                table: "UserTickets",
                column: "TicketSourceId",
                principalTable: "UserTicketSource",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserTickets_UserTicketStatus_TicketStatusId",
                table: "UserTickets",
                column: "TicketStatusId",
                principalTable: "UserTicketStatus",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Departments_DepartmentId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_UserTickets_AspNetUsers_AssignedManagerId",
                table: "UserTickets");

            migrationBuilder.DropForeignKey(
                name: "FK_UserTickets_AspNetUsers_AssignedUserId",
                table: "UserTickets");

            migrationBuilder.DropForeignKey(
                name: "FK_UserTickets_Departments_AssignedDepartmentId",
                table: "UserTickets");

            migrationBuilder.DropForeignKey(
                name: "FK_UserTickets_UserTicketPriority_TicketPriorityId",
                table: "UserTickets");

            migrationBuilder.DropForeignKey(
                name: "FK_UserTickets_UserTicketSource_TicketSourceId",
                table: "UserTickets");

            migrationBuilder.DropForeignKey(
                name: "FK_UserTickets_UserTicketStatus_TicketStatusId",
                table: "UserTickets");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "UserTicketPriority");

            migrationBuilder.DropTable(
                name: "UserTicketSource");

            migrationBuilder.DropTable(
                name: "UserTicketStatus");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropIndex(
                name: "IX_UserTickets_AssignedDepartmentId",
                table: "UserTickets");

            migrationBuilder.DropIndex(
                name: "IX_UserTickets_AssignedManagerId",
                table: "UserTickets");

            migrationBuilder.DropIndex(
                name: "IX_UserTickets_AssignedUserId",
                table: "UserTickets");

            migrationBuilder.DropIndex(
                name: "IX_UserTickets_TicketPriorityId",
                table: "UserTickets");

            migrationBuilder.DropIndex(
                name: "IX_UserTickets_TicketSourceId",
                table: "UserTickets");

            migrationBuilder.DropIndex(
                name: "IX_UserTickets_TicketStatusId",
                table: "UserTickets");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_DepartmentId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "AssignedDepartmentId",
                table: "UserTickets");

            migrationBuilder.DropColumn(
                name: "AssignedManagerId",
                table: "UserTickets");

            migrationBuilder.DropColumn(
                name: "AssignedUserId",
                table: "UserTickets");

            migrationBuilder.DropColumn(
                name: "TicketPriorityId",
                table: "UserTickets");

            migrationBuilder.DropColumn(
                name: "TicketSourceId",
                table: "UserTickets");

            migrationBuilder.DropColumn(
                name: "TicketStatusId",
                table: "UserTickets");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "ProductTypeId",
                table: "UserTickets",
                newName: "Status");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1",
                column: "CreateDate",
                value: new DateTime(2025, 11, 26, 14, 39, 23, 724, DateTimeKind.Local).AddTicks(1453));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2",
                column: "CreateDate",
                value: new DateTime(2025, 11, 26, 14, 39, 23, 724, DateTimeKind.Local).AddTicks(1476));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3",
                column: "CreateDate",
                value: new DateTime(2025, 11, 26, 14, 39, 23, 724, DateTimeKind.Local).AddTicks(1487));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "4",
                column: "CreateDate",
                value: new DateTime(2025, 11, 26, 14, 39, 23, 724, DateTimeKind.Local).AddTicks(1493));

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5",
                column: "CreateDate",
                value: new DateTime(2025, 11, 26, 14, 39, 23, 724, DateTimeKind.Local).AddTicks(1497));
        }
    }
}
