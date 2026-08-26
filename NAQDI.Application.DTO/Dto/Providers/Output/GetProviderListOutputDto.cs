namespace CREDIT.Application.DTO.Dto.Providers.Output
{
    public class GetProviderListOutputDto  : EntityDto
    {
        public string NameAr { set; get; }
        public string NameEn { set; get; }
        public string Key { get; set; }
        public string BankCode { set; get; }
        public string DescriptionAr { set; get; }
        public string DescriptionEn { set; get; }
        public int Order { set; get; }
        public string QuotaionUrl { set; get; }
        public string ApprovalUrl { set; get; }
        public string NamespaceTypeName { set; get; }
        public string ClassTypeName { set; get; }
        public string Token { set; get; }
        public bool IsActive { set; get; }
        public bool IsBank { get; set; }

    }
}
