namespace NAQDI.Core.Dto.Profile.Output
{
    public class GetUserStatisticsOutput
    {
        public int? UserLatestQuotationsCount { get; set; }
        public int? UserSelectedQuotationsCount { get; set; }

        public string  EndedPropertyLoanCount { get; set; }
        public int? UserTicketsCount { get; set; }
        public string NewProductLoansCount { get; set; }
        public int? UserActiveLoanCount { get; set; }

    }
}
