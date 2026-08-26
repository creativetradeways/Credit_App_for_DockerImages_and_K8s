using CREDIT.Auth.Core.Entities.Identity;

namespace CREDIT.Auth.Core.Global
{
    //public interface IGlobalInfo
    //{
    //    public string UserName { get; set; }
    //    public string UserId { get; set; }
    //    public string EmailAddress { get; set; }
    //    public string PhoneNumber { get; set; }
    //    public string ClientId { set; get; }
    //    public string SessionID { get; set; }
    //    public string ClientDateOfBirth { set; get; }
    //    public   string Lang { get; set; }
    //    public   string channel { get; set; }
    //    public static string lang { get; set; }
    //    public static string Channel { get; set; }
    //    public string DeviceId { get; set; }
    //}
    public class GlobalInfo //: IGlobalInfo
    {
        public string UserName { get; set; }
        public string UserId { get; set; }         
        public string EmailAddress { get; set; }
        public string PhoneNumber  { get; set; }
        public string ClientId    { set; get; }
        public string SessionID    { get; set; }
        public string ClientDateOfBirth { set; get; }
        public static string lang { get; set; }
        public static string Channel { get; set; }
        public string DeviceId { get; set; }
        public string Lang { get; set; }
        public string channel { get; set; }
        public int ProviderId { get; set; }
        public int UserTypeId { get; set; }

        public void SetValues(string UserName, string UserId, string lang, string channel ,
             string EmailAddress,
             string PhoneNumber,
             string ClientId,             
             string SessionID ,
             string birthdate,
             int ProviderId,
             int UserTypeId)
        {
            this.UserName = UserName;
            this.UserId = UserId;
            this.EmailAddress= EmailAddress;
            this.PhoneNumber = PhoneNumber;
            this.ClientId = ClientId;            
            this.SessionID = SessionID;
            this.ClientDateOfBirth = birthdate;
            GlobalInfo.lang = lang;
            GlobalInfo.Channel = channel;
            this.ProviderId = ProviderId;
            this.UserTypeId = UserTypeId;
        }

        public bool IsSaudi(string Nin)
        {
            return Nin.StartsWith("1");
        }
        public bool IsNonSaudi(string Nin)
        {
            return Nin.StartsWith("2");
        }
        public bool IsGovernment(int JobSectorCode)
        {
            return JobSectorCode == 1;
        }
        public bool IsGosi(int JobSectorCode)
        {
            return JobSectorCode != 1;
        }

        public static bool LangIsArabic()
        {
            return lang == "ar";
        }
        public static bool LangIsEnglish()
        {
            return lang == "en";
        }
    }
}
