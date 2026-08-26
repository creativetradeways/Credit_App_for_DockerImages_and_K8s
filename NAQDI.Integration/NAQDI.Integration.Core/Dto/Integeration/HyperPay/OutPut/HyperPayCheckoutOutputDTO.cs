namespace CREDIT.Integration.Core.Dto.Integeration.HyperPay.OutPut
{
    public class HyperPayCheckoutOutputDTO
    {
     public string CheckoutId { get; set; }
     public string MerchantTransactionId { get; set; }
    }


    public class HyperPayCheckoutResponse
    {
        public Result Result { get; set; }
        public string BuildNumber { get; set; }
        public string Timestamp { get; set; }
        public string Ndc { get; set; }
        public string Id { get; set; }
        public string Integrity { get; set; }
        public string MerchantTransactionId { get; set; }
    }
    public class HyperPayAmountOutDTO
    {
       public decimal Amount { get; set; }
    }

    public class Result
    {
        public string Code { get; set; }
        public string Description { get; set; }
    }


}
