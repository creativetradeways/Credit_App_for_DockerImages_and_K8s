using NAQDI.Core.Dto.Integraion.SMS;
using System.Threading.Tasks;

namespace NAQDI.Core.Notifications
{
    public interface ISmsNotification
    {
        Task<bool> SendSmsAsync(SmsRequestDto model);

    }
}
