using CREDIT.Core.Enum;
using System.Collections.Generic;

namespace CREDIT.Application.DTO.Dto.Funding.Output
{
    public class CanGetFundingOutputDto
	{
		
		public CanGetFundingEnum ResultCode { get; set; } 
        public int RemainingHoursToGetFunding { set; get; }
		public bool HasActiveQuotations { set; get; }
        public List<CheckoutFundingOutputDto> ActiveQuotations { get; set; } = new List<CheckoutFundingOutputDto>();
        public bool CanGetFunding { get; set; }
        public string productName { get; set; }
    }
}
