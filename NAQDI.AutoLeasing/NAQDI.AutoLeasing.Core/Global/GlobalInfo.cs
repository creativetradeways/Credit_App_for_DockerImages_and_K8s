namespace NAQDI.AutoLeasing.Core.Global
{
    public class GlobalInfo
    {
        public string UserName { get; set; }
        public string UserId { get; set; }
         
        public string EmailAddress { get; set; }
        public string PhoneNumber   { get; set; }
        public string ClientId      { set; get; }
        public string ClientDateOfBirth { set; get; }
        public string Token         { get; set; }
        public string SessionId        { get; set; }


        public static string Lang { get; set; }
        public static string Channel { get; set; }

        public void SetValues(string lang, string channel)
        {
            GlobalInfo.Lang = lang;
            GlobalInfo.Channel = channel;
        }
        public void SetValues(string userName, string userId,
             string emailAddress,
             string phoneNumber,
             string clientId,
             string token,
             string sessionId ,
             string ClientDateOfBirth)
        {
            this.UserName = userName;
            this.UserId = userId;
            this.EmailAddress= emailAddress;
            this.PhoneNumber = phoneNumber;
            this.ClientId = clientId;
            this.Token = token;
            this.SessionId = sessionId;
            this.ClientDateOfBirth = ClientDateOfBirth;
        }
    }
}
