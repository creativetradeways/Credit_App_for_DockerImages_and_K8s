using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Credit.Shared.Enum
{
    public enum UserTypeEnum
    {
        CreditUser = 1,// طالب تمويل - مستخدم عادي
        CreditAdminUser = 2,// مدير النظام ب كردت - نوف

        ProviderAdminUser = 3,// مدير جهة التمويل
        ProviderUser = 4, // موظف جهة التمويل
        FinanceUserDashboard = 5 
    }
}