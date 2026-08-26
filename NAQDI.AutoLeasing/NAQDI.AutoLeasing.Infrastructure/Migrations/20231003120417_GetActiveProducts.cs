using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NAQDI.AutoLeasing.Infrastructure.Migrations
{
	public partial class GetActiveProducts : Migration
	{
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			var query = @"GO

/****** Object:  StoredProcedure [dbo].[getActiveFundings]    Script Date: 03-Oct-23 3:06:52 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		Ahmed Epps
-- Create date: 03/10/2023
-- Description:	can Get Funding
-- =============================================
CREATE OR ALTER  PROCEDURE [dbo].[getActiveFundings]
@clientId nvarchar(50) ,  
@canGetFundingPeriod int,
@dbNames nvarchar(1000)

AS
BEGIN
SET NOCOUNT ON;

declare @ControlTable TABLE (DbId int NOT NULL,DbName nvarchar(100))
INSERT INTO @ControlTable SELECT ROW_NUMBER() OVER(ORDER BY value ASC) AS DbId,  value AS DbName
FROM STRING_SPLIT(@dbNames, ',')
--Select * from @ControlTable

declare @Query nvarchar(MAX) = ''

	declare @DbId int
	declare @DbName nvarchar(100) = ''

	while exists (select * from @ControlTable)
	begin
		select @DbId = (select top 1 DbId from @ControlTable)
		select @DbName = (select top 1 DbName from @ControlTable)
		IF EXISTS (SELECT name FROM master.sys.databases WHERE name = @DbName)
		BEGIN
		set @Query = @Query +'SELECT Q.* FROM [' +@DBName + '].[dbo].[ApprovementQueue] Q 
							  INNER JOIN  [' +@DBName + '].[dbo].[InquiryRequest] I 
							  ON Q.ExternalId = I.ExternalId where I.ClientId = '''+@clientId+''' 
							  AND DATEADD(HOUR, '+CONVERT(nvarchar(20), @canGetFundingPeriod, 113)+', Q.CreateDate) >= GETDATE()
							  AND ErrorCode <> 2 UNION ALL '
		END
	    delete @ControlTable where DbId = @DbId
end

set @Query = SUBSTRING(@Query, 1, len(@Query)-10) + ' ORDER BY CreateDate DESC'
--Select @Query
EXECUTE sp_executesql @Query
END
GO


";
			migrationBuilder.Sql(query);
		}

		protected override void Down(MigrationBuilder migrationBuilder)
		{
			var query = @"DROP PROCEDURE [dbo].[getActiveFundings]
GO";
			migrationBuilder.Sql(query);
		}
	}
}
