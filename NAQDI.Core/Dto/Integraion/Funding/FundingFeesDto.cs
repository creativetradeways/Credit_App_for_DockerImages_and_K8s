using System;

namespace CREDIT.Core.Dto.Integraion.Funding
{
    public class FundingFeesDto
    {
        public decimal FeesValue { set; get; }
        public int FeesCode { set; get; }
        public decimal PercentageValue { get; set; }
    }
}
