namespace CREDIT.Integration.Core.Dto.Integeration.Providers
{
    public class BlackListRequestModel
    {
        public string ReferenceID { get; set; }
        public int ClientIDTypeCode { get; set; }
        public string ClientID { get; set; }
        public string ClientFullNameEn { get; set; }
        public string ClientFullNameAr { get; set; }
        public string BirthDate { get; set; }

    }
}
