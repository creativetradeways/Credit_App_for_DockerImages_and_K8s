namespace CREDIT.Integration.Application.Services.SMS
{
    public class SMSRequestDTO
    {     
        public string? Email { set; get; }
        public int ProductType { set; get; }
        public string? QuotationNo { set; get; }
        public string? SystemUrl { set; get; }
        public string? PhoneNumber { get; set; }
        public string? MessageBody { get; set; }
        public string? Method { get; set; }
        public string? Module { get; set; }
        public string? Channel { get; set; }
        public string? ReferenceId { get; set; }
        public string? LinkToBeShortened { get; set; }
        public string? SmsTemplate { get; set; }

        public string? Otp { get; set; }  
        public string? Provider { get; set; }  
        public string? Status { get; set; }    
        public string? BankName { get; set; }  
        public string? Location { get; set; }  
        public string? DeviceName { get; set; } 
        public string? ClientId { get;  set; } 
        public string? UserId { get; set; }  
        public int UserTypeId { get; set; }
    }
}
