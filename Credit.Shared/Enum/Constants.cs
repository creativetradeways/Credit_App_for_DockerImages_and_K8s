

namespace Credit.Shared.Enum
{
    public class Constants
    {
        public static int CreditUserType { get; private set; } = (int)UserTypeEnum.CreditUser;        
        public static int CreditAdminUser { get; private set; } = (int)UserTypeEnum.CreditAdminUser;        
        public static int ProviderAdminUser { get; private set; } = (int)UserTypeEnum.ProviderAdminUser;        
        public static int ProviderUser { get; private set; } = (int)UserTypeEnum.ProviderUser;
        public static int FinanceUserDashboard { get; private set; } = (int)UserTypeEnum.FinanceUserDashboard;
    }
}
