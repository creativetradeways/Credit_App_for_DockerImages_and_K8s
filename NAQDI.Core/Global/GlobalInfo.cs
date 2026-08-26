namespace CREDIT. Core.Global
{
    public class GlobalInfo
    {
        public virtual string UserName { get;  set; }
        public virtual string UserId { get;  set; }
        public string EmailAddress { get;  set; }
        public string PhoneNumber { get;  set; }
        public string ClientId {  set; get; }
        public string ClientDateOfBirth {  set; get; }
        public string SessionId { get;  set; }
        public static string Lang { get;  set; }
        public static string Channel { get;  set; }
        public int? ProviderId { get; set; }
		public int? UserTypeId { get; set; }

		public static void SetLang(string lang)
        {
            GlobalInfo.Lang = lang;
        }
        public virtual void SetValues(string lang, string channel)
        {
            GlobalInfo.Lang = lang;
            GlobalInfo.Channel = channel;
        }
        public void SetValues(string userName, string userId,
             string emailAddress,
             string phoneNumber,
             string clientId,             
             string sessionId,
             string ClientDateOfBirth,
             int? ProviderId,
			 int? UserTypeId)
        {
            this.UserName = userName;
            this.UserId = userId;
            this.EmailAddress = emailAddress;
            this.PhoneNumber = phoneNumber;
            this.ClientId = clientId;            
            this.SessionId = sessionId;
            this.ClientDateOfBirth = ClientDateOfBirth;
            this.ProviderId = ProviderId;
            this.UserTypeId = UserTypeId;
        }

        public void SetUserId(string userId)
        {
            this.UserId = userId;
        }

        public bool IsSaudi(string Nin)
        {
            return Nin.StartsWith("1");
        }
        public bool IsNonSaudi(string Nin)
        {
            return Nin.StartsWith("2");
        }        

        public bool LangIsArabic()
        {
            return Lang == "ar";
        }
        public bool LangIsEnglish()
        {
            return Lang == "en";
        }
    }
}
