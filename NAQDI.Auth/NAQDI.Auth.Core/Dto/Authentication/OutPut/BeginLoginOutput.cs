namespace CREDIT.Auth.Core.Dto.Authentication.OutPut
{
    public class BeginLoginOutput
    {
        //public static BeginLoginOutput Create(string OTP, bool Status, bool IsBlocked)
        //{
        //   var output  = new BeginLoginOutput();

        //    output.OTP =OTP ;
        //    output.Status =Status ;
        //    output.IsBlocked = IsBlocked;
        //    return  output;
        //}
        public string OTP { get; set; }
        public bool Status { get; set; }
        public bool IsBlocked { get; set; }
		public string PhoneNumber { get; set; }
	}
}
