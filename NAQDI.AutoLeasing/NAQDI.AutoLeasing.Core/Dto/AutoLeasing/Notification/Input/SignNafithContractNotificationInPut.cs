using NAQDI.AutoLeasing.Core.Dto.Integraion.Funding;
using System;
using System.Collections.Generic;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Notification.Input
{
    public class SignNafithContractNotificationInPut
    {
        public string ReferenceId { set; get; }
        public int StatusCode { set; get; }
        public string StatusDescription { set; get; }
        public DateTime? SignedDate { set; get; }
        public string? ClientFinanceIBAN { set; get; }
        public List<AttachmentDto> Attachmentfromfinanceprovider { get; set; }
    }
}
