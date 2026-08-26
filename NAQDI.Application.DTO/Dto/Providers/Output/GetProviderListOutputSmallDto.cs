namespace CREDIT.Application.DTO.Dto.Providers.Output
{
    public class GetProviderListOutputSmallDto : EntityDto
    {
        public string nameAr { set; get; }
        public string nameEn { set; get; }
        public string key { get; set; }
        public string bankCode { set; get; }
        public string descriptionAr { set; get; }
        public string descriptionEn { set; get; }
        public int order { set; get; }
        public string quotaionUrl { set; get; }
        public string approvalUrl { set; get; }
        public string namespaceTypeName { set; get; }
        public string classTypeName { set; get; }
        public string token { set; get; }
        public bool isActive { set; get; }
        public bool isBank { get; set; }

    }
}
