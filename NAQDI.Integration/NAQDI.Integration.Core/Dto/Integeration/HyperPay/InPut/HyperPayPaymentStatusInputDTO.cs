using CREDIT.Core.Enum;

namespace CREDIT.Integration.Core.Dto.Integeration.HyperPay.InPut
{
    public class HyperPayPaymentStatusInputDTO
    {
        public string CheckoutId { get; set; }
        public string MerchantTransactionId { get; set; }
        public ProductTypeEnum ProductType { get; set; }
        public string ReferenceId { set; get; }
        public string ExternalId { set; get; }
        public bool IsApplePay { get; set; }

    }

    public class HyperPayPaymentStatusInput
    {
        public string AccessToken { get; set; }
        public string CheckoutId { get; set; }
        public string MerchantTransactionId { get; set; }
        public string EntityId { get; set; }
    }
}
