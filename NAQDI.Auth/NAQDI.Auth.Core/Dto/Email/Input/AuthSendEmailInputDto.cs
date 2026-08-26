using CREDIT.Auth.Core.Enum;
using CREDIT.Integration.Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Dto.Email.Input
{
    public class AuthSendEmailInputDto
    {
        public static AuthSendEmailInputDto Create(
            string Lang,
            string UserId,
            string QuotationNo,
            string CreateionDate,
            string Status,
            string Type,
            string Provider,
            EN_MailMethodsEnum Method,
            string To,
            string ClientId,
            int ProductTypeId,
            string Token,
         //  string Message
         string? RandomPassword = null
            )
        {
            var output = new AuthSendEmailInputDto();
           output.Lang = Lang ;
           output.UserId = UserId ;
           output.QuotationNo = QuotationNo ;
           output.CreateionDate = CreateionDate ;
           output.Status = Status ;
           output.Type = Type ;
           output.Provider = Provider ;
           output.Method = Method ;
           output.To = To ;
           output.ClientId = ClientId ;
           output.ProductTypeId = ProductTypeId ;
           output.Token = Token ;
         //   output.Message = Message;
         output.RandomPassword = RandomPassword ;
            return output;
        }
        public string Lang { get;  private set; }
        public string UserId { get; private set; }
        public string QuotationNo { get; private set; }
        public string CreateionDate { get; private set; }
        public string Status { get; private set; }
        public string Type { get; private set; }
        public string Provider { get; private set; }
        public EN_MailMethodsEnum Method { get; private set; } 
        public string To { get; private set; } 
        public string ClientId { get; private set; }
        public int ProductTypeId { set; get; }
        public string Token { get; private set; }
        // public string Message { get; private set; }
        public string RandomPassword { get; private set; }
    }
}
