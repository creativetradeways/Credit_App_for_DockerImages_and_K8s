namespace CREDIT.Auth.Core.Dto.Authentication.OutPut
{
    public class DeteleAccountOutput
    {
        public static DeteleAccountOutput Create(bool Status, string OTP)
        {
            DeteleAccountOutput obj = new DeteleAccountOutput();
            obj.Status = Status;
            obj.OTP = OTP; 
            return obj;
        }
        public bool Status { private set; get; }
        public string OTP {private set; get; }
    }

}
