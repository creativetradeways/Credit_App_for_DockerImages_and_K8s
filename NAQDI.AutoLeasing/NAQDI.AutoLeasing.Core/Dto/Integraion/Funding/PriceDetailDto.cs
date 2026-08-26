namespace NAQDI.AutoLeasing.Core.Dto.Integraion.Funding
{
    public class PriceDetailDto
    {
        public int PriceTypeCode { set; get; }
        public decimal PriceValue { set; get; }
        public decimal PercentageValue { set; get; }
        public decimal Deductible { set; get;}
    }
}
