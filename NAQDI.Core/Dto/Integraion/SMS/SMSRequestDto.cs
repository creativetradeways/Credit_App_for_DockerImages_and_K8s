using CREDIT.Core.Enum;
using CREDIT.Core.Global;

namespace CREDIT.Core.Dto.Integraion.SMS
{
    public class SmsRequestDto
    {
        public static SmsRequestDto Create(string Email,
            int ProductType, string QuotationNo, string SystemUrl, string PhoneNumber, string SmsTemplate, string Otp,
            string Provider, string Method, string Module, string Channel, string ReferenceId, string LinkToBeShortened, string Status, string BankName)
        {
            SmsRequestDto obj = new SmsRequestDto();

            if (Status != null)
                obj.Status = Status;
            else
                obj.Status = "";

            if (string.IsNullOrEmpty( Email )  || 
                ProductType < 1 || 
                string.IsNullOrEmpty(PhoneNumber ) ||
                string.IsNullOrEmpty(SmsTemplate ) ||
                string.IsNullOrEmpty(Method ) || 
                string.IsNullOrEmpty(Module ) ||
                string.IsNullOrEmpty(ReferenceId ) )
            {
                throw new AppException(ExceptionEnum.FieldIsRequired);
            }

            obj.Email = Email;
            obj.ProductType = ProductType;
            obj.QuotationNo = QuotationNo;
            obj.SystemUrl = SystemUrl;
            obj.PhoneNumber = PhoneNumber;
           // obj.MessageBody = MessageBody;
            obj.SmsTemplate = SmsTemplate;
            obj.Otp = Otp;
            obj.Provider = Provider;
            obj.Method = Method;
            obj.Module = Module;
            obj.Channel = Channel;
            obj.ReferenceId = ReferenceId;
            obj.LinkToBeShortened = LinkToBeShortened;
            obj.Status = Status;
            obj.BankName = BankName;
            return obj;
        }

        private SmsRequestDto() { }
        public string Email { set; get; }
        public int ProductType { set; get; }
        public string QuotationNo { set; get; }
        public string SystemUrl { set; get; }
        public string PhoneNumber { get; set; }
       // public string MessageBody { get; set; }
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
