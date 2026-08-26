namespace CREDIT.Application.DTO.Dto.Profile.Output
{
    public class GetUserStatisticsOutputDto
    {
        public int? UserLatestQuotationsCount { get; set; }

        public string  EndedPersonalLoanCount { get; set; }
        public int? UserTicketsCount { get; set; }
        public string NewProductLoansCount { get; set; }
        public int? UserActiveLoanCount { get; set; }
        public int? UserSelectedQuotationsCount { get; set; }

        public int? EndedPropertyLoanCount { get; set; }

    }
}
