using NAQDI.AutoLeasing.Core.Entities.Base;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Notifications
{
    public class ProviderNotificationCredential : Entity
    {
        public string ProviderKey { get; set; }
        public string ProviderUserName { get; set; }
        public string ProviderPassword { get; set; }

    }
}
