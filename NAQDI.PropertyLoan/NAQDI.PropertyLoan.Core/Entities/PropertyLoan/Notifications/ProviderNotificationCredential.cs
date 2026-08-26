using NAQDI.Core.Entities.Base;

namespace NAQDI.Core.Entities.PropertyLoan.Notifications
{
    public class ProviderNotificationCredential : Entity
    {
        public string ProviderKey { get; set; }
        public string ProviderUserName { get; set; }
        public string ProviderPassword { get; set; }

    }
}
