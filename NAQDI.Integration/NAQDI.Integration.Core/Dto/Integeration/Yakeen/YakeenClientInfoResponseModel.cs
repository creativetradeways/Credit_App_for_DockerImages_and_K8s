namespace CREDIT.Integration.Core.Dto.Integeration.Yakeen
{
    public class YakeenClientInfoResponseModel
    {
        public string ClientId { set; get; }
        public string ClientDateOfBirth { set; get; }

        public string FirstNameAr { set; get; }
        public string MiddelNameAr { set; get; }
        public string MiddelNameEn { set; get; }

        public string LastNameAr { set; get; }
        public string LastNameEn { set; get; }
        public string FirstNameEn { set; get; }
        public string NationalityCode { set; get; }
        public string GenderCode { set; get; }
        public string SocialStatusCode { set; get; }
        public string ClientIdIssuePlaceCode { set; get; }
        public string ClientIdIssuePlace { set; get; }
        public bool Expired { set; get; }
        public string ClientIdExpiryDate { set; get; }
        public int ClientIDTypeCode { set; get; }

        public int Id { set; get; }

    }
}
