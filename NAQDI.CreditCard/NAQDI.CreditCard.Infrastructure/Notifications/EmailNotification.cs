using NAQDI.CreditCard.Core.Helpers;
using NAQDI.CreditCard.Core.Notifications;
using NAQDI.CreditCard.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NAQDI.CreditCard.Core.Dto.Integraion.Email;

namespace NAQDI.CreditCard.Infrastructure.Notifications
{
    public class EmailNotification : IEmailNotification
    {
        private readonly IHttpClient _httpClient;
        private readonly AppSettingsConfiguration _settings;


        public EmailNotification(IHttpClient httpClient, AppSettingsConfiguration settings)
        {
            _httpClient = httpClient;
            _settings = settings;
        }
        public async Task<bool> SendMailAsync(SendEmailInput model)
        {             
            var response = await this._httpClient.PostAsync(_settings.SystemUrl.SendEmail, model);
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
