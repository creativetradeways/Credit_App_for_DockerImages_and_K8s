namespace Credit.Shared.Helpers
{
    public class UserSession

    {
        public static string GetUserSession(string userName, string sessionId)
        {
            return "u:" + userName + "s:" + sessionId;
        }
        public static string GetUserSessionByUserName(string userName)
        {
            return "u:" + userName;
        }

    }

}
