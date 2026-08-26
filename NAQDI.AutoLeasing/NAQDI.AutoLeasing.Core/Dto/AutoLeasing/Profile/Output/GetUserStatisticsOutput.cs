namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Profile.Output
{
    public class GetUserStatisticsOutput
    {
        public int? UserLatestQuotationsCount { get; set; }
        public string EndedPersonalLoanCount { get; set; }
        public int? UserTicketsCount { get; set; }
        public string NewProductLoansCount { get; set; }
        public int? UserActiveLoanCount { get; set; }

    }
}
