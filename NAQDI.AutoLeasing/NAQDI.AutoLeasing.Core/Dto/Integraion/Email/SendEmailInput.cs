using NAQDI.AutoLeasing.Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Dto.Integraion.Email
{
    public class SendEmailInput
    {
        public string Lang { get; set; }
        public string UserId { get; set; }
        public string QuotationNo { get; set; }
        public string CreationDate { get; set; }
        public string Status { get; set; }
        public string Type { get; set; }
        public string Provider { get; set; }
        public MailMethodEnum Method { get; set; }
        public string To { get; set; }
    }
}
