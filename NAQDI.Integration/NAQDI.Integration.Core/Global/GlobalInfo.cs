namespace CREDIT.Integration.Core.Global
{
    public class GlobalInfo
    {
        public string UserName { get; set; }
        public string UserId { get; set; }
         
        public string EmailAddress { get; set; }
        public string PhoneNumber   { get; set; }
        public string ClientId      { set; get; }
        public string SessionID        { get; set; }
        public string ClientDateOfBirth { set; get; }


        public static string lang { get; set; }
        public static string Channel { get; set; }
        public string DeviceId { get; set; }

        public void SetValues(string UserName, string UserId, string lang, string channel ,
             string EmailAddress,
             string PhoneNumber,
             string ClientId,             
             string SessionID ,
             string birthdate)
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
