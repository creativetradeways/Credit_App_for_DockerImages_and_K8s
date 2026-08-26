using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Enum;

namespace CREDIT.Auth.Core.Permissions
{
    public static class TicketRolePermissions
    {
        public static readonly UserRoleEnum[] CreateRoles = new[]
        {
        UserRoleEnum.Administrator,
        UserRoleEnum.CustomerServiceDepartmentManager,
        UserRoleEnum.CustomerServiceDepartmentUser,
        };

        public static readonly UserRoleEnum[] ResolveRoles = new[]
        {
        UserRoleEnum.BusinessDevelopmentDepartmentManager,
        UserRoleEnum.CustomerServiceDepartmentManager,
        UserRoleEnum.FinanceDepartmentManager
        };

        public static readonly UserRoleEnum[] CloseRoles = new[]
        {
        UserRoleEnum.Administrator,
        UserRoleEnum.CustomerServiceDepartmentManager,
        UserRoleEnum.CustomerServiceDepartmentUser,
        };
    }
}
