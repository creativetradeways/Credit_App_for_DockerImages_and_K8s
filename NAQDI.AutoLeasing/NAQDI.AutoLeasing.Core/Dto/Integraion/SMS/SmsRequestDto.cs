using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Dto.Integraion.SMS
{
    public class SmsRequestDto
    {
        public string Email { set; get; }
        public string ProductType { set; get; }
        public string QuotationNo { set; get; }
        public string SystemUrl { set; get; }
        public string PhoneNumber { get; set; }
        public string MessageBody { get; set; }
        public string SmsTemplate { get; set; }
        public string Otp { get; set; }
        public string Provider { get; set; }
        public string Method { get; set; }
        public string Module { get; set; }
        public string Channel { get; set; }
        public string ReferenceId { get; set; }
        public string LinkToBeShortened { get; set; }
        public string Status { get; set; }
        public string BankName { get; set; }
    }
}
