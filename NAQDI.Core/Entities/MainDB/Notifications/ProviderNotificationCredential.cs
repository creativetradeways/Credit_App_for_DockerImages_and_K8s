using CREDIT.Core.Entities.Base;

namespace CREDIT.Core.Entities. Notifications
{
    public class ProviderNotificationCredential : Entity
    {
        public string ProviderKey { get; set; }
        public string ProviderUserName { get; set; }
        public string ProviderPassword { get; set; }

    }
}
