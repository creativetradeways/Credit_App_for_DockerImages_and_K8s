using NAQDI.AutoLeasing.Core.Enum;
using System;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Profile.Output
{
    public class GetActiveUserFundingRequestOutput
    {
        public string ProviderName { get; set; }
        public string FundingNo { get; set; }
        public FundingStatusEnum FundingStatusEnum { get; set; }
        public int RestDaysTillFundingEnd { get; set; }
        public decimal FundingAmount { get; set; }
        public DateTime FundingStartDate { get; set; }
        public DateTime FundingEndDate { get; set; }
        public string ReferenceId { get; set; }
        public string AgreementFileUrl { get; set; }
    }

}
