using CREDIT.Auth.Core.Enum;
using CREDIT.Core.Entities.Users;

namespace CREDIT.Auth.Application.Dashboard.Services
{
    public class Constants
    {
        public static int CreditUserType { get; private set; } = (int)UserTypeEnum.CreditUser;        
        public static int CreditAdminUser { get; private set; } = (int)UserTypeEnum.CreditAdminUser;
        public static int ProviderAdminUser { get; private set; } = (int)UserTypeEnum.ProviderAdminUser;        
        public static int ProviderUser { get; private set; } = (int)UserTypeEnum.ProviderUser;        
        public static int ProviderSalesManagerUser { get; private set; } = (int)UserTypeEnum.ProviderSalesManagerUser;        
        public static int ProviderSalesEmployeeUser { get; private set; } = (int)UserTypeEnum.ProviderSalesEmployeeUser;        
    }
}
