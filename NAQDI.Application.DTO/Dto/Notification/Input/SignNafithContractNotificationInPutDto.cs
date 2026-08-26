using Microsoft.AspNetCore.Http;
using CREDIT.Core.Dto.Integraion.Funding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Application.DTO.Dto.Notification.Input
{
    public class SignNafithContractNotificationInPutDto
    {
        public string ReferenceId { set; get; }
        public int StatusCode { set; get; }
        public string StatusDescription { set; get; }
        public DateTime? SignedDate { set; get; }
        public string ClientFinanceIBAN { set; get; }
        public List<AttachmentDto> Attachmentfromfinanceprovider { get; set; }
    }
}
