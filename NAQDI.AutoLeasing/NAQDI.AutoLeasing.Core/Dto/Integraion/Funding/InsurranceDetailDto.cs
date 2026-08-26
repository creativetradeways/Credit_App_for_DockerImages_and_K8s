using System.Collections.Generic;

namespace NAQDI.AutoLeasing.Core.Dto.Integraion.Funding
{
    public class InsurranceDetailDto
    {
        public string InsurenecCompanyName { set; get; }
        public int InsurenecCompanyCode { set; get; }
        public List<PriceDetailDto> PriceDetails { set; get; }
    }
}
