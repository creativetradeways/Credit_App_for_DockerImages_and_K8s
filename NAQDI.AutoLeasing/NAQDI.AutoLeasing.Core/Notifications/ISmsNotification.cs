using NAQDI.AutoLeasing.Core.Dto.Integraion.SMS;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Notifications
{
    public interface ISmsNotification
    {
        Task<bool> SendSmsAsync(SmsRequestDto model);

    }
}
