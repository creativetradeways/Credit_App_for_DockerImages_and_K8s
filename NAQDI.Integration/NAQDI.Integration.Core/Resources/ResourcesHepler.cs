using CREDIT.Integration.Core.Resources;

namespace  CREDIT.Integration.Core.Resources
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
