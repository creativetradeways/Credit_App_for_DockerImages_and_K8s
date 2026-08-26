namespace NAQDI.Core.Dto.Integraion.Wathq
{
    public class RealEstateDetailDto
    {
        public string DeedSerial { set; get; }
        public string RegionCode { set; get; }
        public string RegionName { set; get; }
        public int CityCode { set; get; }
        public string CityName { set; get; }
        public string RealEstateTypeName { set; get; }
        public string LandNumber { set; get; }
        public string PlanNumber { set; get; }
        public decimal Area { set; get; }
        public string AreaText { set; get; }
        public decimal DistrictCode { set; get; }
        public string DistrictName { set; get; }
        public string LocationDescription { set; get; }
        public int Constrained { set; get; }
        public int Halt { set; get; }
        public int Pawned { set; get; }
        public int Testament { set; get; }
        public int IsNorthRiyadhExceptioned { set; get; }
        public RealEstateBorderDetailDto RealEstateBorderDetails { set; get; }


    }
}
