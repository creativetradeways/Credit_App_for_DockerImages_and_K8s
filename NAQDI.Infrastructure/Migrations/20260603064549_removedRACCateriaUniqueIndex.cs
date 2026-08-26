using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class removedRACCateriaUniqueIndex : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RacCriteria_ProviderId_JobSectorId_IsSaudi_ProductTypeId",
                schema: "Prv",
                table: "RacCriteria");

            migrationBuilder.CreateIndex(
                name: "IX_RacCriteria_ProviderId_JobSectorId_IsSaudi_ProductTypeId",
                schema: "Prv",
                table: "RacCriteria",
                columns: new[] { "ProviderId", "JobSectorId", "IsSaudi", "ProductTypeId" },
                filter: "[IsDeleted] = 0");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RacCriteria_ProviderId_JobSectorId_IsSaudi_ProductTypeId",
                schema: "Prv",
                table: "RacCriteria");

            migrationBuilder.CreateIndex(
                name: "IX_RacCriteria_ProviderId_JobSectorId_IsSaudi_ProductTypeId",
                schema: "Prv",
                table: "RacCriteria",
                columns: new[] { "ProviderId", "JobSectorId", "IsSaudi", "ProductTypeId" },
                unique: true,
                filter: "[IsDeleted] = 0");
        }
    }
}
