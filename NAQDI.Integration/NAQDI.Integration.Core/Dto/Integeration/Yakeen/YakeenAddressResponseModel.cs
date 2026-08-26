namespace CREDIT.Integration.Core.Dto.Integeration.Yakeen
{
    public class YakeenAddressResponseModel
    {
        public int Id { set; get; }
        public int ClientBuildingNo { get; set; }
        public int ClientZipCode { get; set; }
        public int ClientAdditionalNumber { get; set; }
        public int ClientUnitNo { get; set; }
        public string ClientCityCode { get; set; }
        public string ClientCity { get; set; }
        public string ClientDistrict { get; set; }
        public string ClientStreet { get; set; }
    }
}
