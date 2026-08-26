using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Integration.Infrastructure.Migrations
{
    public partial class removeuniqueYakeenId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Use raw SQL to conditionally drop the index only if it exists
            migrationBuilder.Sql(@"
                IF EXISTS (
                    SELECT 1 
                    FROM sys.indexes 
                    WHERE name = 'IX_YakeenClient_ClientId' 
                    AND object_id = OBJECT_ID('Intg.YakeenClient')
                )
                BEGIN
                    DROP INDEX IX_YakeenClient_ClientId ON Intg.YakeenClient
                END
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_YakeenClient_ClientId",
                schema: "Intg",
                table: "YakeenClient",
                column: "ClientId",
                unique: true,
                filter: "[ClientId] IS NOT NULL");
        }
    }
}
