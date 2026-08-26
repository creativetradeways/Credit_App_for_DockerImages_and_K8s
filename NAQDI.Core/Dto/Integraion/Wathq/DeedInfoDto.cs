namespace CREDIT.Core.Dto.Integraion.Wathq
{
    public class DeedInfoDto
    {
        public decimal DeedArea { set; get; }
        public string DeedAreaText { set; get; }
        public bool IsRealEstateConstrained { set; get; }
        public bool IsRealEstateHalted { set; get; }
        public bool IsRealEstateMortgaged { set; get; }
        public bool IsRealEstateTestamented { set; get; }
    }
}
