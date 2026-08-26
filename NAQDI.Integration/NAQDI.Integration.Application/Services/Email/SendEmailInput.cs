using CREDIT.Integration.Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Application.Services.Email
{
    public class SendEmailInput
    {
        public string? Lang { get; set; }
        public string? UserId { get; set; }
        public string? QuotationNo { get; set; }
        public string? CreationDate { get; set; }
        public string? Status { get; set; }
        public string? Type { get; set; }
        public string? Provider { get; set; }
        public EN_MailMethodsEnum Method { get; set; }
        public string? To { get; set; }
        public string? ClientId { get; set; }
        public int ProductTypeId { set; get; }
        public string? UserName { get; set; }
        public string? Token { get; set; }
        // public string? Message { get; set; }
        public string? RandomPassword { get; set; }
        public string? PendingCount { get; set; } = null;
        public string? ReasonOfDecision { get; set; } = null;
        public string? TicketNo { get; set; }
        public string? TicketStatus { get; set; }

    }
}
