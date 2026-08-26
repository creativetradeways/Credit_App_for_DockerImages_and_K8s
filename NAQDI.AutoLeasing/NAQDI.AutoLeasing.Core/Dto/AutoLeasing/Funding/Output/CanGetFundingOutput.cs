using NAQDI.AutoLeasing.Core.Enum;
using System.Collections.Generic;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Funding.Output
{
    public class CanGetFundingOutput
    {
		public CanGetFundingEnum ResultCode { get; set; }
		public bool CangGetFunding { set; get; }
		public int RemainingHoursToGetFunding { set; get; }
		public bool HasActiveQuotations { set; get; }
		public List<CheckoutFundingOutput> ActiveQuotations { get; set; } = new List<CheckoutFundingOutput>();
	}
}
