using NAQDI.CreditCard.Core.Helpers;
using NAQDI.CreditCard.Core.Notifications;
using NAQDI.CreditCard.Core;
using System.Threading.Tasks;
using NAQDI.CreditCard.Core.Dto.Integraion.SMS;

namespace NAQDI.CreditCard.Infrastructure.Notifications
{
    public class SmsNotification : ISmsNotification
    {
        private readonly IHttpClient _httpClient;
        private readonly AppSettingsConfiguration _settings;
        public SmsNotification(IHttpClient httpClient, AppSettingsConfiguration settings)
        {
            _httpClient = httpClient;
            _settings = settings;
        }
        public async Task<bool> SendSmsAsync(SmsRequestDto model)
        {
            var response = await this._httpClient.PostAsync(_settings.SystemUrl.SendSms, model);
            if (response == null ||
                response.StatusCode == System.Net.HttpStatusCode.BadRequest ||
                response.Content == null ||
                string.IsNullOrEmpty(response.Content.ReadAsStringAsync().Result))
            {
                return false;
            }
            return true;
        }
    }
}
