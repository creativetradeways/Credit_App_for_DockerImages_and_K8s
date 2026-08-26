using CREDIT.Auth.Core.Resources;

namespace  CREDIT.Auth.Core.Resources
{
    public class ResourcesHepler
    {     
        public static string GetMessage(string key)
        {
            return Messages.ResourceManager.GetString(key);
        }       
        public static string GetTranslation(string key)
        {
            return Messages.ResourceManager.GetString(key);
        }
    }
}
