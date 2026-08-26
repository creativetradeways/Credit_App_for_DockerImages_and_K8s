using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Dto.Integraion.Email
{

    public class SendEmailInput
    {
        public static SendEmailInput Create(string CreationDate, MailMethodsEnum Method, string Provider, string QuotationNo, string To,
            string Type, string UserId, string ClientId, int ProductTypeId, string Lang = null, string Status = null, string? PendingCount=null, string ReasonOfDecision=null)
        {
            SendEmailInput obj = new SendEmailInput();

            if (Lang != null)
                obj.Lang = Lang;
            else
                obj.Lang = GlobalInfo.Lang;

            if (Status != null)
                obj.Status = Status;
            else
                obj.Status = "";

            if (string.IsNullOrEmpty(CreationDate )||               
                string.IsNullOrEmpty(Provider )||
                string.IsNullOrEmpty("QuotationNo")|| 
                string.IsNullOrEmpty(To)|| 
                string.IsNullOrEmpty(Type)||
                string.IsNullOrEmpty(UserId )|| 
                string.IsNullOrEmpty("ClientId" )|| 
                ProductTypeId < 0||
                Method < 0  )
            {
                throw new AppException(ExceptionEnum.FieldIsRequired); 
            }
            obj.CreationDate = CreationDate;
            obj.Method = Method;
            obj.Provider = Provider;
            obj.QuotationNo = QuotationNo;
            obj.To = To;
            obj.Type = Type;
            obj.UserId = UserId;
            obj.ClientId = ClientId;
            obj.ProductTypeId = ProductTypeId;
            obj.PendingCount = PendingCount;
            obj.ReasonOfDecision = ReasonOfDecision;

            return obj;
        }

        public static SendEmailInput CreateTicketInfo(string CreationDate, MailMethodsEnum Method, string TicketNo, string TicketStatus, string To,
         string Lang = null)
        {
            SendEmailInput obj = new SendEmailInput();

            if (Lang != null)
                obj.Lang = Lang;
            else
                obj.Lang = GlobalInfo.Lang;

            obj.To = To;
            obj.Method = Method;
            obj.TicketNo = TicketNo;
            obj.TicketStatus = TicketStatus;

            return obj;
        }

        public static SendEmailInput CreateChangePassword(
            string CreationDate, 
            MailMethodsEnum Method, 
            string emailTo, 
            string userId, 
            string userFullName,            
            string Lang = null)
        {
            SendEmailInput obj = new SendEmailInput();

          
            obj.CreationDate = CreationDate;
            obj.Method = Method;
            obj.To = emailTo;
            obj.UserId = userId;           
            obj.UserName = userFullName;

            if (Lang != null)
                obj.Lang = Lang;
            else
                obj.Lang = GlobalInfo.Lang;

            return obj;
        }

        public string Lang { get; private set; }
        public string UserId { get; private set; }
        public string QuotationNo { get; private set; }
        public string CreationDate { get; private set; }
        public string Status { get; private set; }
        public string Type { get; private set; }
        public string Provider { get; private set; }
        public MailMethodsEnum Method { get; private set; }
        public string To { get; private set; }
        public string ClientId { get; private set; }
        public int ProductTypeId { private set; get; }
        public string? UserName { get; set; }

        public string? PendingCount { get; set; } = null;
        public string? ReasonOfDecision { get; set; } = null;

        public string? TicketNo { get; set; }

        public string? TicketStatus  { get; set; }

        // public string Message { get; set; }
    }
}
