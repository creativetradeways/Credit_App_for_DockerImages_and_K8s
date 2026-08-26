using System;

namespace CREDIT.Application.DTO.Dto.Funding.Output
{
    public class FundingFeesOutputDto
    {
        public decimal FeesValue { set; get; }
        public int FeesTypeId { set; get; }
        public decimal PercentageValue { get; set; }
        public string FeesNameAr { set; get; }
        public string FeesNameEn { set; get; }
    }
}
