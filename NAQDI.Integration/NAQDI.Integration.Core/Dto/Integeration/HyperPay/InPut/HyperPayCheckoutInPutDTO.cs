using CREDIT.Core.Enum;
using Refit;


namespace CREDIT.Integration.Core.Dto.Integeration.HyperPay.InPut
{
    public class HyperPayCheckoutInPutDTO
    {
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "SAR";
        public string PaymentType { get; set; } = "DB";
        public string MerchantTransactionId { get; set; }
        public bool Integrity { get; set; } = true;
        public bool IsApplePay { get; set; }
        public int ProductTypeId { get; set; }
    }
    public class HyperPayAmountInPutDTO
    {
        public ProductTypeEnum ProductTypeId { get; set; }
    }



    public class HyperPayCheckoutInPut
    {
        [AliasAs("entityId")]
        public string EntityId { get; set; }

        [AliasAs("amount")]
        public string Amount { get; set; }

        [AliasAs("currency")]
        public string Currency { get; set; }

        [AliasAs("paymentType")]
        public string PaymentType { get; set; }

        [AliasAs("integrity")]
        public string Integrity { get; set; }

        [AliasAs("merchantTransactionId")]
        public string MerchantTransactionId { get; set; }

        [AliasAs("payout")]
        public string PayOutJSON { get; set; }

        [AliasAs("transferOption")]
        public string TransferOption { get; set; }
       
        [AliasAs("configId")]
        public string ConfigId { get; set; }

        [AliasAs("token")]
        public string AccessToken { get; set; }

        [AliasAs("customer.email")]
        public string Email { get; set; }

        [AliasAs("billing.street1")]
        public string BillingStreet1 { get; set; }

        [AliasAs("billing.city")]
        public string BillingCity { get; set; }

        [AliasAs("billing.state")]
        public string BillingState { get; set; }
        [AliasAs("billing.country")]
        public string BillingCountry { get; set; }

        [AliasAs("billing.postcode")]
        public string BillingPostCode { get; set; }
        [AliasAs("customer.givenName")]
        public string CustomerGivenName { get; set; }
        [AliasAs("customer.surname")]
        public string CustomerSurName { get; set; }
    }
    public class Beneficiary
    {

        //public string BeneficiaryName { get; set; }
        //public string IBAN { get; set; }
        //public string Address1 { get; set; }
        //public string Address2 { get; set; }
        //public string Address3 { get; set; }
        //public string SWIFTCODE { get; set; }

        public string name { get; set; }
        public string accountId { get; set; }
        public string address1 { get; set; }
        public string address2 { get; set; }
        public string address3 { get; set; }
        public string bankIdBIC { get; set; }
        public string debitCurrency { get; set; }
        public string transferAmount { get; set; }
        public string transferCurrency { get; set; }

    }

    public class PayoutModel
    {
        public string transferOption { get; set; } // "0" = real-time, "7" = batch
        public string period { get; set; } // "yyyy-MM-dd"
        public string configId { get; set; }
        public List<Beneficiary> beneficiary { get; set; }
    }

}
