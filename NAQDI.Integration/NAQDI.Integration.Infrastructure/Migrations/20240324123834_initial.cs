using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Integration.Infrastructure.Migrations
{
    public partial class initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Intg");

            migrationBuilder.CreateTable(
                name: "BlackListServiceRequest",
                schema: "Intg",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    CreateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    UpdateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    UpdateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ReferenceID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClientIDTypeCode = table.Column<int>(type: "int", nullable: false),
                    ClientID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClientFullNameEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClientFullNameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsTheUserOnBlacklist = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BlackListServiceRequest", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DakhleeClient",
                schema: "Intg",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    CreateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    UpdateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    UpdateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ClientId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    IsGoverment = table.Column<bool>(type: "bit", nullable: false),
                    IsExpired = table.Column<bool>(type: "bit", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    BasicWage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    HousingAllowance = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    OtherAllowance = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EmployerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WorkingMonths = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmploymentStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeNameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeNameEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AgencyCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AgencyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AccountNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BankCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BankName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeJobNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeJobTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AgencyEmploymentDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PayMonth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BasicSalary = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalAllownces = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalDeductions = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NetSalary = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DakhleeClient", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MobileVerificationClient",
                schema: "Intg",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    CreateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    UpdateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    UpdateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ClientId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MobileVerificationClient", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NafathRequest",
                schema: "Intg",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    CreateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    UpdateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    UpdateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NationalId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Service = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequestId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TransId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Random = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NafathRequest", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SimahClient",
                schema: "Intg",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    CreateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    UpdateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    UpdateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ClientId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClientReport = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsExpired = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SimahClient", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SimahTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Token = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SimahTokens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "YakeenAddress",
                schema: "Intg",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    CreateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    UpdateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    UpdateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ClientId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    BuildingNumber = table.Column<int>(type: "int", nullable: false),
                    ZipCode = table.Column<int>(type: "int", nullable: false),
                    AdditionalNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UnitNumber = table.Column<int>(type: "int", nullable: false),
                    CityCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    City = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    District = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Street = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsExpired = table.Column<bool>(type: "bit", nullable: false),
                    PostCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Latitude = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Longitude = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    City_L2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Street_L2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    District_L2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YakeenAddress", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "YakeenClient",
                schema: "Intg",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    CreateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    UpdateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    UpdateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ClientId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DateOfBirth = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    FirstNameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MiddelNameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FatherNameT = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FamilyNameT = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastNameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FirstNameT = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GrandFatherNameT = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NationalityCode = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    GenderCode = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false),
                    SexDescAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SexDescEn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MaritalStatusDescAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MaritalStatusDescEn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IdIssuePlaceDescEN = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IdIssuePlaceDescAR = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Expired = table.Column<bool>(type: "bit", nullable: false),
                    IdIssueDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IdExpirationDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClientIDTypeCode = table.Column<int>(type: "int", nullable: false),
                    MaritalStatusCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SexCode = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YakeenClient", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "YakeenTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Token = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YakeenTokens", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BlackListServiceRequest",
                schema: "Intg");

            migrationBuilder.DropTable(
                name: "DakhleeClient",
                schema: "Intg");

            migrationBuilder.DropTable(
                name: "MobileVerificationClient",
                schema: "Intg");

            migrationBuilder.DropTable(
                name: "NafathRequest",
                schema: "Intg");

            migrationBuilder.DropTable(
                name: "SimahClient",
                schema: "Intg");

            migrationBuilder.DropTable(
                name: "SimahTokens");

            migrationBuilder.DropTable(
                name: "YakeenAddress",
                schema: "Intg");

            migrationBuilder.DropTable(
                name: "YakeenClient",
                schema: "Intg");

            migrationBuilder.DropTable(
                name: "YakeenTokens");
        }
    }
}
