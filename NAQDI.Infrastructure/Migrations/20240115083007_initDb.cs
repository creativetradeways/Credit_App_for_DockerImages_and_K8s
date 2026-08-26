using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class initDb : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AccountActivationNotificationRequest",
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
                    ReferenceID = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    StatusCode = table.Column<int>(type: "int", nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", maxLength: 2147483647, nullable: true),
                    AccountStatus = table.Column<int>(type: "int", nullable: false),
                    ProductNameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ProductNameEn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ProductDescAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ProductDescEn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountActivationNotificationRequest", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AccountActivationNotificationResponse",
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
                    ReferenceID = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    StatusCode = table.Column<int>(type: "int", nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", maxLength: 2147483647, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountActivationNotificationResponse", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AccountCreationResponse",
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
                    ReferenceID = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    StatusCode = table.Column<int>(type: "int", nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", maxLength: 2147483647, nullable: true),
                    AccountStatus = table.Column<int>(type: "int", nullable: false),
                    ProductNameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ProductNameEn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ProductDescAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ProductDescEn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountCreationResponse", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Agreement",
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
                    ExternalId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    ReferenceId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    ProviderId = table.Column<long>(type: "bigint", nullable: false),
                    ProviderName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ServerIp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Agreement", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AttachmentFormat",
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
                    table.PrimaryKey("PK_AttachmentFormat", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AttachmentNotificationRequest",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReferenceId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttachmentNotificationRequest", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BankCode",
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
                    table.PrimaryKey("PK_BankCode", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "City",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnglishRegion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ArabicRegion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_City", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClientIdType",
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
                    table.PrimaryKey("PK_ClientIdType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Country",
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
                    table.PrimaryKey("PK_Country", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DwellingType",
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
                    table.PrimaryKey("PK_DwellingType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Education",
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
                    table.PrimaryKey("PK_Education", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ErrorCode",
                columns: table => new
                {
                    Code = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    EnglishText = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ArabicText = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    EnglishDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ArabicDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ErrorCode", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "FundingIban",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Iban = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BankCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExternalId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    ProviderId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FundingIban", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Gender",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gender", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IBANClarification",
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
                    BankNameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BankNameEn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BankCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IBANClarification", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Invoice",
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
                    SerialNo = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    ExternalId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    ReferenceId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    ProviderId = table.Column<long>(type: "bigint", nullable: false),
                    ProviderName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    QRCodeImagePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QRCode = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invoice", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JobSector",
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
                    table.PrimaryKey("PK_JobSector", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LoanType",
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
                    table.PrimaryKey("PK_LoanType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Nationality",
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
                    table.PrimaryKey("PK_Nationality", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Occupation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsCitizen = table.Column<bool>(type: "bit", nullable: true),
                    IsMale = table.Column<bool>(type: "bit", nullable: true),
                    Code = table.Column<int>(type: "int", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Occupation", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PersonalLoansProduct",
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
                    table.PrimaryKey("PK_PersonalLoansProduct", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductType",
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
                    table.PrimaryKey("PK_ProductType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Provider",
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
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NameEn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Key = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    BankCode = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: true),
                    DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DescriptionEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubmitAttachmentUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    InitialQuotaionUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    QuotaionUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ApprovalUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Token = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    MaxTrials = table.Column<int>(type: "int", nullable: false),
                    LastStart = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastSuccess = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VatNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CrNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsBank = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Provider", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProviderNotificationCredentials",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProviderKey = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProviderUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProviderPassword = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProviderNotificationCredentials", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SocialStatus",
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
                    table.PrimaryKey("PK_SocialStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    CreateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    CreateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    UpdateUser = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    UpdateUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleteUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    Id = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ClientId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    YakeenClientId = table.Column<int>(type: "int", nullable: true),
                    SimahReportId = table.Column<int>(type: "int", nullable: true),
                    DakhleeClientId = table.Column<int>(type: "int", nullable: true),
                    YakeenAddressId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AttachmentToUpload",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AttachmentCode = table.Column<int>(type: "int", nullable: false),
                    AttachmntNameAr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AttachmntNameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AttachmentNotificationRequestId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttachmentToUpload", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AttachmentToUpload_AttachmentNotificationRequest_AttachmentNotificationRequestId",
                        column: x => x.AttachmentNotificationRequestId,
                        principalTable: "AttachmentNotificationRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserUploadedAttachment",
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
                    AttachmentFormatCode = table.Column<int>(type: "int", nullable: false),
                    AttachmentName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AttachmentPath = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ReferenceId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AttachmentNotificationRequestId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserUploadedAttachment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserUploadedAttachment_AttachmentFormat_AttachmentFormatCode",
                        column: x => x.AttachmentFormatCode,
                        principalTable: "AttachmentFormat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserUploadedAttachment_AttachmentNotificationRequest_AttachmentNotificationRequestId",
                        column: x => x.AttachmentNotificationRequestId,
                        principalTable: "AttachmentNotificationRequest",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "InvoiceFile",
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
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ServerIp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InoviceId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvoiceFile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvoiceFile_Invoice_InoviceId",
                        column: x => x.InoviceId,
                        principalTable: "Invoice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AccountCreationRequest",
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
                    ReferenceID = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    ProductTypeId = table.Column<int>(type: "int", nullable: false),
                    ClientID = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ClientIDTypeCode = table.Column<int>(type: "int", nullable: false),
                    ClientDateOfBirth = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    NationalityCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    GenderCode = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: true),
                    BaiscMonthlySalary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Allowances = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    JobSectorCode = table.Column<int>(type: "int", nullable: true),
                    SocialStatusCode = table.Column<int>(type: "int", maxLength: 2, nullable: false),
                    ClientFullNameEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ClientFullNameAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MobileNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ClientBuildingNo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ClientZipCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ClientAdditionalNumber = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ClientCityCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ClientDistrict = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ClientStreet = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CurrencyCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    PostCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Longitude = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BuildingNumber = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Latitude = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    District = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    District_L2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Street = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    City = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    City_L2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    UnitNumber = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Street_L2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountCreationRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccountCreationRequest_ClientIdType_ClientIDTypeCode",
                        column: x => x.ClientIDTypeCode,
                        principalTable: "ClientIdType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AccountCreationRequest_JobSector_JobSectorCode",
                        column: x => x.JobSectorCode,
                        principalTable: "JobSector",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AccountCreationRequest_ProductType_ProductTypeId",
                        column: x => x.ProductTypeId,
                        principalTable: "ProductType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AccountCreationRequest_SocialStatus_SocialStatusCode",
                        column: x => x.SocialStatusCode,
                        principalTable: "SocialStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FinalApprovalRequest",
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
                    ReferenceId = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    MobileNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    ClientIBAN = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: true),
                    ClientFinanceProviderCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    PostCode = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    City = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Longitude = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    BuildingNumber = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Latitude = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    District = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    District_L2 = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    AdditionalNumber = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Street = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    City_L2 = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    UnitNumber = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Street_L2 = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(128)", nullable: true),
                    Key = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ProviderId = table.Column<long>(type: "bigint", nullable: false),
                    ProviderName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinalApprovalRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinalApprovalRequest_Provider_ProviderId",
                        column: x => x.ProviderId,
                        principalTable: "Provider",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FinalApprovalRequest_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "InitInquiry",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ClientDateOfBirth = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    YakeenId = table.Column<long>(type: "bigint", nullable: true),
                    DakhleeId = table.Column<long>(type: "bigint", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    ProductTypeId = table.Column<int>(type: "int", nullable: false),
                    BlackListServiceRequestId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InitInquiry", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InitInquiry_ProductType_ProductTypeId",
                        column: x => x.ProductTypeId,
                        principalTable: "ProductType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InitInquiry_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "InquiryRequest",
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
                    ExternalId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    ProductTypeId = table.Column<int>(type: "int", nullable: false),
                    ClientId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ClientIdTypeCode = table.Column<int>(type: "int", nullable: false),
                    ClientDateOfBirth = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    FirstNameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MiddelNameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LastNameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FirstNameEn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LastNameEn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MiddelNameEn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NationalityCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    GenderCode = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: true),
                    BaiscMonthlySalary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Allowances = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OtherExpenses = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TypeOfSalary = table.Column<bool>(type: "bit", nullable: false),
                    JobSectorCode = table.Column<int>(type: "int", nullable: true),
                    EducationCode = table.Column<int>(type: "int", nullable: true),
                    SocialStatusCode = table.Column<int>(type: "int", maxLength: 2, nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    JobPosition = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EmployeeStatus = table.Column<bool>(type: "bit", nullable: true),
                    ClientIdIssuePlaceCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: true),
                    ClientIdIssuePlace = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ClientIdExpiryDate = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    TypeOfDwellingCode = table.Column<int>(type: "int", nullable: false),
                    FirstPayment = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PersonalLoansProductTypeId = table.Column<int>(type: "int", nullable: false),
                    LoanAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Totalcurrentloansdeduction = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FinancePeriod = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InquiryRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InquiryRequest_ClientIdType_ClientIdTypeCode",
                        column: x => x.ClientIdTypeCode,
                        principalTable: "ClientIdType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InquiryRequest_DwellingType_TypeOfDwellingCode",
                        column: x => x.TypeOfDwellingCode,
                        principalTable: "DwellingType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InquiryRequest_Education_EducationCode",
                        column: x => x.EducationCode,
                        principalTable: "Education",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InquiryRequest_JobSector_JobSectorCode",
                        column: x => x.JobSectorCode,
                        principalTable: "JobSector",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InquiryRequest_PersonalLoansProduct_PersonalLoansProductTypeId",
                        column: x => x.PersonalLoansProductTypeId,
                        principalTable: "PersonalLoansProduct",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InquiryRequest_ProductType_ProductTypeId",
                        column: x => x.ProductTypeId,
                        principalTable: "ProductType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InquiryRequest_SocialStatus_SocialStatusCode",
                        column: x => x.SocialStatusCode,
                        principalTable: "SocialStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InquiryRequest_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UserLoan",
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
                    ExternalId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    ReferenceId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ProviderId = table.Column<long>(type: "bigint", nullable: false),
                    ProviderName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LoanAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Commission = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsAmountTransfered = table.Column<bool>(type: "bit", nullable: false),
                    DeliverDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeliverAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsCommissionTransfered = table.Column<bool>(type: "bit", nullable: false),
                    CommissionTransferedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProductTypeId = table.Column<int>(type: "int", nullable: false),
                    QuotationNo = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    IsContractSignedByNafith = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLoan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserLoan_Provider_ProviderId",
                        column: x => x.ProviderId,
                        principalTable: "Provider",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserLoan_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FinalApprovalRequestAttachment",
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
                    AttachmentName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AttachmentPath = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    AttachmentFile = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    FinalApprovalRequestId = table.Column<long>(type: "bigint", nullable: false),
                    AttachmentCode = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinalApprovalRequestAttachment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinalApprovalRequestAttachment_AttachmentFormat_AttachmentCode",
                        column: x => x.AttachmentCode,
                        principalTable: "AttachmentFormat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FinalApprovalRequestAttachment_FinalApprovalRequest_FinalApprovalRequestId",
                        column: x => x.FinalApprovalRequestId,
                        principalTable: "FinalApprovalRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FinalApprovalResponse",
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
                    ReferenceId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatusCode = table.Column<int>(type: "int", nullable: false),
                    Errors = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuotationNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FirstPayment = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaxLimitOfFinancing = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AdminFees = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LoanStartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LoanEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AnnualInterest = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AmountFinancing = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalAmountFinancing = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MonthlyPayment = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProfitRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FinancePeriod = table.Column<long>(type: "bigint", nullable: false),
                    InterestRateType = table.Column<bool>(type: "bit", nullable: false),
                    FinalApprovalRequestId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinalApprovalResponse", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinalApprovalResponse_FinalApprovalRequest_FinalApprovalRequestId",
                        column: x => x.FinalApprovalRequestId,
                        principalTable: "FinalApprovalRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FundingRequest",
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
                    ExternalId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    InquiryId = table.Column<long>(type: "bigint", nullable: false),
                    ClientId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    IsInititalRequest = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FundingRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FundingRequest_InquiryRequest_InquiryId",
                        column: x => x.InquiryId,
                        principalTable: "InquiryRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InitialFundingRequest",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExternalId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReferenceId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(128)", nullable: true),
                    InquiryRequestId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InitialFundingRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InitialFundingRequest_InquiryRequest_InquiryRequestId",
                        column: x => x.InquiryRequestId,
                        principalTable: "InquiryRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InitialFundingRequest_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SignedLoanContractAttachments",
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
                    AttachmentCode = table.Column<int>(type: "int", nullable: false),
                    ReferenceId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SignContractDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsContractSignedByNafith = table.Column<bool>(type: "bit", nullable: true),
                    AttachmentNameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AttachmentNameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserLoanId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SignedLoanContractAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SignedLoanContractAttachments_AttachmentFormat_AttachmentCode",
                        column: x => x.AttachmentCode,
                        principalTable: "AttachmentFormat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SignedLoanContractAttachments_UserLoan_UserLoanId",
                        column: x => x.UserLoanId,
                        principalTable: "UserLoan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FundingRequestAttachment",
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
                    AttachmentName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AttachmentPath = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    AttachmentFile = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    FundingRequestId = table.Column<long>(type: "bigint", nullable: false),
                    AttachmentCode = table.Column<int>(type: "int", nullable: true),
                    AttachmentFormatId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FundingRequestAttachment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FundingRequestAttachment_AttachmentFormat_AttachmentFormatId",
                        column: x => x.AttachmentFormatId,
                        principalTable: "AttachmentFormat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FundingRequestAttachment_FundingRequest_FundingRequestId",
                        column: x => x.FundingRequestId,
                        principalTable: "FundingRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FundingResponse",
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
                    ReferenceId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    ExternalId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    ProviderId = table.Column<long>(type: "bigint", nullable: false),
                    ProviderName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FundingRequestId = table.Column<long>(type: "bigint", nullable: false),
                    StatusCode = table.Column<int>(type: "int", nullable: false),
                    Errors = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuotationNo = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    QuotationExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MaxLimitOfFinancing = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AdminFees = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LoanStartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LoanEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AnnualInterest = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AmountFinancing = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalAmountFinancing = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MonthlyPayment = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProfitRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FinancePeriod = table.Column<int>(type: "int", nullable: false),
                    InterestRateType = table.Column<bool>(type: "bit", nullable: false),
                    ThereIsAccount = table.Column<bool>(type: "bit", nullable: false),
                    SalaryAccount = table.Column<bool>(type: "bit", nullable: false),
                    RequierdOpenAccount = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FundingResponse", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FundingResponse_FundingRequest_FundingRequestId",
                        column: x => x.FundingRequestId,
                        principalTable: "FundingRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FundingResponse_Provider_ProviderId",
                        column: x => x.ProviderId,
                        principalTable: "Provider",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ApprovementQueue",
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
                    ExternalId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    ReferenceId = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    QuotationNo = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Key = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ProviderId = table.Column<long>(type: "bigint", nullable: false),
                    ProviderName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ProductTypeId = table.Column<int>(type: "int", nullable: false),
                    ProcessingTries = table.Column<int>(type: "int", nullable: false),
                    ServiceRequest = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ServiceResponse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ServiceResponseTimeInSeconds = table.Column<double>(type: "float", nullable: false),
                    Channel = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ServerIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ErrorCode = table.Column<int>(type: "int", nullable: false),
                    ErrorDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProccessedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsLocked = table.Column<bool>(type: "bit", nullable: false),
                    IsCancelled = table.Column<bool>(type: "bit", nullable: false),
                    CancelationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CancelledBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    FundingResponseId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprovementQueue", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApprovementQueue_FundingResponse_FundingResponseId",
                        column: x => x.FundingResponseId,
                        principalTable: "FundingResponse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ApprovementQueue_Provider_ProviderId",
                        column: x => x.ProviderId,
                        principalTable: "Provider",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ApprovementQueue_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FundingResponseAttachment",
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
                    AttachmentCode = table.Column<int>(type: "int", nullable: false),
                    AttachmentName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FundingResponseId = table.Column<long>(type: "bigint", nullable: false),
                    AttachmentType = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FundingResponseAttachment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FundingResponseAttachment_AttachmentFormat_AttachmentCode",
                        column: x => x.AttachmentCode,
                        principalTable: "AttachmentFormat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FundingResponseAttachment_FundingResponse_FundingResponseId",
                        column: x => x.FundingResponseId,
                        principalTable: "FundingResponse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RequestedProviderAttachment",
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
                    AttachmentCode = table.Column<int>(type: "int", nullable: false),
                    AttachmentNameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AttachmentNameEn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FundingResponseId = table.Column<long>(type: "bigint", nullable: false),
                    ProviderId = table.Column<int>(type: "int", nullable: false),
                    ReferenceId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExternalId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsUploaed = table.Column<bool>(type: "bit", nullable: true),
                    ActualFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualPath = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestedProviderAttachment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RequestedProviderAttachment_FundingResponse_FundingResponseId",
                        column: x => x.FundingResponseId,
                        principalTable: "FundingResponse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AttachmentFormat",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "كشف حساب لاخر 6 شهور", "Statement of account for last 6 months" },
                    { 2, 2, true, "خطاب تعريف راتب", "Salary introduction letter" },
                    { 3, 3, true, "خطاب تحويل راتب", "Salary transfer letter" },
                    { 4, 5, true, "اخرى", "Other" }
                });

            migrationBuilder.InsertData(
                table: "City",
                columns: new[] { "Id", "ArabicRegion", "Code", "EnglishRegion", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, "منطقة الرياض", 1, "RIYADH REGION", true, "الرياض ", "RIYADH" },
                    { 2, "منطقة مكة المكرمة", 2, "MAKKAH REGION ", true, "جدة", "JEDDAH" },
                    { 3, "منطقة مكة المكرمة", 3, "MAKKAH REGION", true, "مكه", "MAKKAH" }
                });

            migrationBuilder.InsertData(
                table: "ClientIdType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "مواطن", "Citizen" },
                    { 2, 2, true, "مقيم", "Resident" },
                    { 3, 3, true, "شركة", "Company" }
                });

            migrationBuilder.InsertData(
                table: "DwellingType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "ملك", "owned" },
                    { 2, 2, true, "ايجار", "rent" },
                    { 3, 3, true, "مع اخرين", "With others" },
                    { 4, 4, true, "سكن من جهة العمل", "Housing from the employer" }
                });

            migrationBuilder.InsertData(
                table: "Education",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "لا يوجد", "None" },
                    { 2, 2, true, "لا يوجد", "Primary" },
                    { 3, 3, true, "لا يوجد", "Secondary" },
                    { 4, 4, true, "لا يوجد", "Academic" },
                    { 5, 5, true, "لا يوجد", "High Education" }
                });

            migrationBuilder.InsertData(
                table: "Gender",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, "M", true, "ذكر", "Male" },
                    { 2, "F", true, "انثى", "Female" }
                });

            migrationBuilder.InsertData(
                table: "IBANClarification",
                columns: new[] { "Id", "BankCode", "BankNameAr", "BankNameEn", "CreateDate", "CreateUser", "CreateUserName", "DeleteUserId", "IsDeleted", "UpdateDate", "UpdateUser", "UpdateUserName" },
                values: new object[,]
                {
                    { 1L, "1000", "بنك الأهلي", "Saudi National Bank", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, false, null, null, null },
                    { 2L, "8000", "بنك الراجحي", "Al-Rajhi Bank", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, false, null, null, null },
                    { 3L, "2000", "بنك الرياض", "Riyadh Bank", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, false, null, null, null },
                    { 4L, "0500", "بنك الأنماء", "Alinma Bank", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, false, null, null, null },
                    { 5L, "6000", "بنك الجزيره", "Aljazira Bank", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, false, null, null, null },
                    { 6L, "6500", "بنك السعودي للأستثمار", "Saudi Investment Bank", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, false, null, null, null },
                    { 7L, "1500", "بنك البلاد", "Albilad Bank", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, false, null, null, null },
                    { 8L, "9500", "بنك الإمارات دبي الوطني", "Emirates NBD ", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, false, null, null, null },
                    { 9L, "4500", "بنك الأول", "SABB", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, false, null, null, null },
                    { 10L, "1000", "بنك العربي", "ANB", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, false, null, null, null },
                    { 11L, "1000", "البنك السعودي الفرنسي", "Banque Saudi Fransi", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, false, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "JobSector",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "حكومى", "Goverment" },
                    { 2, 2, true, "خاص", "Private" },
                    { 3, 3, true, "عسكرى", "Military" },
                    { 4, 4, true, "متقاعد", "Retired" },
                    { 5, 5, true, "ضابط", "Officer" },
                    { 6, 6, true, "موظف بنك", "Banker" },
                    { 7, 7, true, "مؤسسة", "Corporation" },
                    { 8, 8, true, "طالب", "Student" },
                    { 9, 9, true, "أخرى", "Other" }
                });

            migrationBuilder.InsertData(
                table: "LoanType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[] { 1, 1, true, "تورق", "Tawarruq" });

            migrationBuilder.InsertData(
                table: "LoanType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[] { 2, 2, true, "مرابحة", "Murabaha" });

            migrationBuilder.InsertData(
                table: "Nationality",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 101, true, "الامارات العربية", "ARAB EMIRATES" },
                    { 2, 102, true, "الاردن", "JORDAN" },
                    { 3, 103, true, "البحرين", "Bahrain" }
                });

            migrationBuilder.InsertData(
                table: "PersonalLoansProduct",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "تمويل تعليمي", "Education Finance" },
                    { 2, 2, true, "شراء مديونية", "Loan Buyout" },
                    { 3, 3, true, "إعادة تمويل", "Refinance" },
                    { 4, 4, true, "تمويل المتقاعدين", "Retiree financing" },
                    { 5, 5, true, "أخرى", "Other" }
                });

            migrationBuilder.InsertData(
                table: "ProductType",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "القروض الشخصية", "Personal Loans" },
                    { 2, 2, true, "القروض السكنية", "Property Loans" },
                    { 3, 3, true, "قروض السيارات", "Car Loans" },
                    { 4, 4, true, "البطاقة الائتمانية", "Credit Cards" },
                    { 5, 5, true, "نقاط بيع", "Point Of Sales" }
                });

            migrationBuilder.InsertData(
                table: "SocialStatus",
                columns: new[] { "Id", "Code", "IsActive", "NameAr", "NameEn" },
                values: new object[,]
                {
                    { 1, 1, true, "اعزب ", "Single Male" },
                    { 2, 2, true, "متزوج", "Married Male " },
                    { 3, 3, true, " غير متزوجة", "Single Female" },
                    { 4, 4, true, "متزوجة ", "Married Female" },
                    { 5, 5, true, "مطلقة", "Divorced Female" },
                    { 6, 6, true, "ارمله", "Widowed Female" },
                    { 7, 7, true, "اخرى", "Other" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AccountCreationRequest_ClientIDTypeCode",
                table: "AccountCreationRequest",
                column: "ClientIDTypeCode");

            migrationBuilder.CreateIndex(
                name: "IX_AccountCreationRequest_JobSectorCode",
                table: "AccountCreationRequest",
                column: "JobSectorCode");

            migrationBuilder.CreateIndex(
                name: "IX_AccountCreationRequest_ProductTypeId",
                table: "AccountCreationRequest",
                column: "ProductTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountCreationRequest_SocialStatusCode",
                table: "AccountCreationRequest",
                column: "SocialStatusCode");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovementQueue_FundingResponseId",
                table: "ApprovementQueue",
                column: "FundingResponseId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovementQueue_ProviderId",
                table: "ApprovementQueue",
                column: "ProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovementQueue_UserId",
                table: "ApprovementQueue",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AttachmentToUpload_AttachmentNotificationRequestId",
                table: "AttachmentToUpload",
                column: "AttachmentNotificationRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalApprovalRequest_ProviderId",
                table: "FinalApprovalRequest",
                column: "ProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalApprovalRequest_UserId",
                table: "FinalApprovalRequest",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalApprovalRequestAttachment_AttachmentCode",
                table: "FinalApprovalRequestAttachment",
                column: "AttachmentCode");

            migrationBuilder.CreateIndex(
                name: "IX_FinalApprovalRequestAttachment_FinalApprovalRequestId",
                table: "FinalApprovalRequestAttachment",
                column: "FinalApprovalRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_FinalApprovalResponse_FinalApprovalRequestId",
                table: "FinalApprovalResponse",
                column: "FinalApprovalRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_FundingRequest_InquiryId",
                table: "FundingRequest",
                column: "InquiryId");

            migrationBuilder.CreateIndex(
                name: "IX_FundingRequestAttachment_AttachmentFormatId",
                table: "FundingRequestAttachment",
                column: "AttachmentFormatId");

            migrationBuilder.CreateIndex(
                name: "IX_FundingRequestAttachment_FundingRequestId",
                table: "FundingRequestAttachment",
                column: "FundingRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_FundingResponse_FundingRequestId",
                table: "FundingResponse",
                column: "FundingRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_FundingResponse_ProviderId",
                table: "FundingResponse",
                column: "ProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_FundingResponseAttachment_AttachmentCode",
                table: "FundingResponseAttachment",
                column: "AttachmentCode");

            migrationBuilder.CreateIndex(
                name: "IX_FundingResponseAttachment_FundingResponseId",
                table: "FundingResponseAttachment",
                column: "FundingResponseId");

            migrationBuilder.CreateIndex(
                name: "IX_InitialFundingRequest_InquiryRequestId",
                table: "InitialFundingRequest",
                column: "InquiryRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_InitialFundingRequest_UserId",
                table: "InitialFundingRequest",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_InitInquiry_ProductTypeId",
                table: "InitInquiry",
                column: "ProductTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_InitInquiry_UserId",
                table: "InitInquiry",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_InquiryRequest_ClientIdTypeCode",
                table: "InquiryRequest",
                column: "ClientIdTypeCode");

            migrationBuilder.CreateIndex(
                name: "IX_InquiryRequest_EducationCode",
                table: "InquiryRequest",
                column: "EducationCode");

            migrationBuilder.CreateIndex(
                name: "IX_InquiryRequest_JobSectorCode",
                table: "InquiryRequest",
                column: "JobSectorCode");

            migrationBuilder.CreateIndex(
                name: "IX_InquiryRequest_PersonalLoansProductTypeId",
                table: "InquiryRequest",
                column: "PersonalLoansProductTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_InquiryRequest_ProductTypeId",
                table: "InquiryRequest",
                column: "ProductTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_InquiryRequest_SocialStatusCode",
                table: "InquiryRequest",
                column: "SocialStatusCode");

            migrationBuilder.CreateIndex(
                name: "IX_InquiryRequest_TypeOfDwellingCode",
                table: "InquiryRequest",
                column: "TypeOfDwellingCode");

            migrationBuilder.CreateIndex(
                name: "IX_InquiryRequest_UserId",
                table: "InquiryRequest",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceFile_InoviceId",
                table: "InvoiceFile",
                column: "InoviceId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestedProviderAttachment_FundingResponseId",
                table: "RequestedProviderAttachment",
                column: "FundingResponseId");

            migrationBuilder.CreateIndex(
                name: "IX_SignedLoanContractAttachments_AttachmentCode",
                table: "SignedLoanContractAttachments",
                column: "AttachmentCode");

            migrationBuilder.CreateIndex(
                name: "IX_SignedLoanContractAttachments_UserLoanId",
                table: "SignedLoanContractAttachments",
                column: "UserLoanId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLoan_ProviderId",
                table: "UserLoan",
                column: "ProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLoan_UserId",
                table: "UserLoan",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserUploadedAttachment_AttachmentFormatCode",
                table: "UserUploadedAttachment",
                column: "AttachmentFormatCode");

            migrationBuilder.CreateIndex(
                name: "IX_UserUploadedAttachment_AttachmentNotificationRequestId",
                table: "UserUploadedAttachment",
                column: "AttachmentNotificationRequestId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccountActivationNotificationRequest");

            migrationBuilder.DropTable(
                name: "AccountActivationNotificationResponse");

            migrationBuilder.DropTable(
                name: "AccountCreationRequest");

            migrationBuilder.DropTable(
                name: "AccountCreationResponse");

            migrationBuilder.DropTable(
                name: "Agreement");

            migrationBuilder.DropTable(
                name: "ApprovementQueue");

            migrationBuilder.DropTable(
                name: "AttachmentToUpload");

            migrationBuilder.DropTable(
                name: "BankCode");

            migrationBuilder.DropTable(
                name: "City");

            migrationBuilder.DropTable(
                name: "Country");

            migrationBuilder.DropTable(
                name: "ErrorCode");

            migrationBuilder.DropTable(
                name: "FinalApprovalRequestAttachment");

            migrationBuilder.DropTable(
                name: "FinalApprovalResponse");

            migrationBuilder.DropTable(
                name: "FundingIban");

            migrationBuilder.DropTable(
                name: "FundingRequestAttachment");

            migrationBuilder.DropTable(
                name: "FundingResponseAttachment");

            migrationBuilder.DropTable(
                name: "Gender");

            migrationBuilder.DropTable(
                name: "IBANClarification");

            migrationBuilder.DropTable(
                name: "InitialFundingRequest");

            migrationBuilder.DropTable(
                name: "InitInquiry");

            migrationBuilder.DropTable(
                name: "InvoiceFile");

            migrationBuilder.DropTable(
                name: "LoanType");

            migrationBuilder.DropTable(
                name: "Nationality");

            migrationBuilder.DropTable(
                name: "Occupation");

            migrationBuilder.DropTable(
                name: "ProviderNotificationCredentials");

            migrationBuilder.DropTable(
                name: "RequestedProviderAttachment");

            migrationBuilder.DropTable(
                name: "SignedLoanContractAttachments");

            migrationBuilder.DropTable(
                name: "UserUploadedAttachment");

            migrationBuilder.DropTable(
                name: "FinalApprovalRequest");

            migrationBuilder.DropTable(
                name: "Invoice");

            migrationBuilder.DropTable(
                name: "FundingResponse");

            migrationBuilder.DropTable(
                name: "UserLoan");

            migrationBuilder.DropTable(
                name: "AttachmentFormat");

            migrationBuilder.DropTable(
                name: "AttachmentNotificationRequest");

            migrationBuilder.DropTable(
                name: "FundingRequest");

            migrationBuilder.DropTable(
                name: "Provider");

            migrationBuilder.DropTable(
                name: "InquiryRequest");

            migrationBuilder.DropTable(
                name: "ClientIdType");

            migrationBuilder.DropTable(
                name: "DwellingType");

            migrationBuilder.DropTable(
                name: "Education");

            migrationBuilder.DropTable(
                name: "JobSector");

            migrationBuilder.DropTable(
                name: "PersonalLoansProduct");

            migrationBuilder.DropTable(
                name: "ProductType");

            migrationBuilder.DropTable(
                name: "SocialStatus");

            migrationBuilder.DropTable(
                name: "User");
        }
    }
}
