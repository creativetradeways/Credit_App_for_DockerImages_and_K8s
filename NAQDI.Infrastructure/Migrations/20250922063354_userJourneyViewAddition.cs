using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CREDIT.Infrastructure.Migrations
{
    public partial class userJourneyViewAddition : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
    CREATE VIEW UserJourneyView AS
SELECT 
    client.FirstNameAr + ' ' + client.LastNameAr AS [name],
    users.ClientId,
    users.PhoneNumber AS mobile,
    users.CreateDate,
    CASE 
        WHEN users.DateOfBirth IS NULL THEN NULL
        ELSE DATEDIFF(YEAR, TRY_CAST(users.DateOfBirth AS DATE), GETDATE()) 
            - CASE 
                WHEN MONTH(TRY_CAST(users.DateOfBirth AS DATE)) > MONTH(GETDATE())
                  OR (MONTH(TRY_CAST(users.DateOfBirth AS DATE)) = MONTH(GETDATE()) 
                  AND DAY(TRY_CAST(users.DateOfBirth AS DATE)) > DAY(GETDATE()))
                THEN 1
                ELSE 0
              END
    END AS age,

    address.City,

    ISNULL(inq.CountOfInquiries, 0) AS count_of_inquiries,
    ISNULL(pre.CountOfPreliminaryOffers, 0) AS count_of_preliminaryoffers,
    ISNULL(req.CountOfRequests, 0) AS count_of_requests,
    ISNULL(req.CountOfApproved, 0) AS count_of_approved,
    ISNULL(req.CountOfRejected, 0) AS count_of_rejected,
    ISNULL(final.CountOfFinalOffers, 0) AS count_of_finaloffers

FROM [dbo].[User] users

-- Latest YakeenClient (one per user)
LEFT JOIN (
    SELECT * FROM (
        SELECT *, ROW_NUMBER() OVER (PARTITION BY CreateUser ORDER BY CreateDate DESC) AS rn
        FROM Intg.YakeenClient
    ) AS yc WHERE rn = 1
) AS client
    ON client.CreateUser = users.Id

-- Latest YakeenAddress (one per user)
LEFT JOIN (
    SELECT * FROM (
        SELECT *, ROW_NUMBER() OVER (PARTITION BY CreateUser ORDER BY CreateDate DESC) AS rn
        FROM Intg.YakeenAddress
    ) AS ya WHERE rn = 1
) AS address
    ON address.CreateUser = users.Id

-- Inquiry counts
LEFT JOIN (
    SELECT CreateUser, COUNT(*) AS CountOfInquiries
    FROM inq.InquiryRequest
    GROUP BY CreateUser
) AS inq ON inq.CreateUser = users.Id

-- Preliminary offers
LEFT JOIN (
    SELECT CreateUser, COUNT(*) AS CountOfPreliminaryOffers
    FROM fnd.FundingResponse
    WHERE IsInititalFunding = 1
    GROUP BY CreateUser
) AS pre ON pre.CreateUser = users.Id

-- Final offers
LEFT JOIN (
    SELECT CreateUser, COUNT(*) AS CountOfFinalOffers
    FROM fnd.FundingResponse
    WHERE IsInititalFunding = 0
    GROUP BY CreateUser
) AS final ON final.CreateUser = users.Id

-- Requests and statuses
LEFT JOIN (
    SELECT 
        CreateUser,
        COUNT(*) AS CountOfRequests,
        SUM(CASE WHEN RequestStatus = 'Approved' THEN 1 ELSE 0 END) AS CountOfApproved,
        SUM(CASE WHEN RequestStatus = 'Rejected' THEN 1 ELSE 0 END) AS CountOfRejected
    FROM Aprv.ApprovementQueue
    GROUP BY CreateUser
) AS req ON req.CreateUser = users.Id
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW UserJourneyView");
        }
    }
}
