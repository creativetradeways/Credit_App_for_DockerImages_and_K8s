using Nest;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Entities.Logging
{
    [Table(nameof(HyperPayIntegration), Schema = "Intg")]
    public class HyperPayIntegration : Log
    {

        [Text(Name = "checkout-Id")]
        public string CheckoutId { get; set; }


        [Text(Name = "merchant-Transaction-Id")]
        public string MerchantTransactionId { get; set; }

        [Text(Name = "amount")]
        public string Amount { get; set; }


        [Text(Name = "request-Data")]
        public string RequestData { get; set; }


        public HyperPayIntegration() : base()
        {

        }
        public HyperPayIntegration(string Method
            , string QueryString
            , string Input
            , DateTime CreateDate
            , string CreateUser
            , string ServerIP
            , string Channel
            , string UserIP
            , string ServiceResponseTimeInSeconds
            , string ErrorCode
            , string ErrorDescription
            , string InnerException
            , string userAgent
            ) : base(Method
                , QueryString
                , Input
                , CreateDate
                , CreateUser
                , ServerIP
                , Channel
                , UserIP
                , ServiceResponseTimeInSeconds
                , ErrorCode
                , ErrorDescription
                , InnerException
                , userAgent)
        {

        }

    }
}
