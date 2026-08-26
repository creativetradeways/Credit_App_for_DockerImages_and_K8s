using System.Globalization;

namespace  CREDIT.Integration.Infrastructure.Resources
{
    public class ResourcesHepler
    {     
        public static string GetMessage(string key)
        {
            return Messages.ResourceManager.GetString(key);
        }
        public static string GetMessageByKeyAndCulture(string key, CultureInfo culture)
        {
            return Messages.ResourceManager.GetString(key, culture);
        }
        public static string GetTranslation(string key)
        {
            return Messages.ResourceManager.GetString(key);
        }

    }
}
