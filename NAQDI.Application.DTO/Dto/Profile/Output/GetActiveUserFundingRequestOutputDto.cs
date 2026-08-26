using CREDIT.Core.Enum;
using System;
using System.Collections.Generic;

namespace CREDIT.Application.DTO.Dto.Profile.Output
{
    public class GetActiveUserFundingRequestOutputDto
    {
        public string ProviderName { get; set; }
        public string FundingNo { get; set; }
        public FundingStatusEnum FundingStatusEnum { get; set; }
        public int RestDaysTillFundingEnd { get; set; }
        public decimal FundingAmount { get; set; }
        public DateTime FundingStartDate { get; set; }
        public DateTime FundingEndDate { get; set; }
        public List<string> ProviderAttachments { get; set; }
        public string AgreementFileUrl { set; get; }         
        public string ReferenceId { get; set; } 
    }

}
