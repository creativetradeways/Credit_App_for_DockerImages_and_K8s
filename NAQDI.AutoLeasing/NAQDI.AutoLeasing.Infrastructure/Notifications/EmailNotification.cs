using NAQDI.AutoLeasing.Core.Helpers;
using NAQDI.AutoLeasing.Core.Notifications;
using NAQDI.AutoLeasing.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NAQDI.AutoLeasing.Core.Dto.Integraion.Email;

namespace NAQDI.AutoLeasing.Infrastructure.Notifications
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
