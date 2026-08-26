using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Dto.Integeration.HyperPay.OutPut
{
    public class HyperPayPaymentStatusOutputDTO
    {
        public string Code { get; set; }
        public string Description { get; set; }
        public bool IsSuccess { get; set; }


    }

    public class PaymentResponseOutput
    {
        public Result result { get; set; }
        public string buildNumber { get; set; }
        public string timestamp { get; set; }
        public string ndc { get; set; }
    }

  
}
