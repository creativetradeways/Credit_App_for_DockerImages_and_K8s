using NAQDI.AutoLeasing.Core.Entities.Base;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Providers.Output
{
    public class GetProviderListOutput : Entity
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
