using System.Collections.Generic;

namespace CREDIT.Integration.Core.Global
{
    public static class NotificatonsType
    {
        public static IDictionary<int, string> NotificationTypes = new Dictionary<int, string>()
        {
            {1, "New Client Registered"},
            {2, "New Client has Assigned "},
            {3, "Client Lost" },
            {4, "New Client To Review" },
            {5, "New Sales Request Created" },
            {6, "New Sales Request Assigned" },
            {7, "New Sales Request To Assign" },
        };
    }
}
