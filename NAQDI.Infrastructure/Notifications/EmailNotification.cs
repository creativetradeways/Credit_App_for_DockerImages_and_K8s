//using CREDIT.Core;
//using CREDIT.Core.Dto.Integraion.Funding;
//using CREDIT.Core.Dto.Integraion;
//using CREDIT.Core.Entities.Logs.Logging;
//using CREDIT.Core.Helpers;
//using CREDIT.Core.Notifications;
//using Newtonsoft.Json;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Text.Json.Nodes;
//using System.Threading.Tasks;
//using CREDIT.Core.Dto.Integraion.Email;
//using CREDIT.Core.Global;
//using System.Threading;

//namespace CREDIT.Infrastructure.Notifications
//{
//    public class EmailNotification : IEmailNotification
//    {
//        private readonly IHttpClient _httpClient;
//        private readonly AppSettingsConfiguration _settings;
//        public EmailNotification(IHttpClient httpClient, AppSettingsConfiguration settings)
//        {
//            _httpClient = httpClient;
//            _settings = settings;
//        }
//        public async Task<bool> SendMailAsync(SendEmailInput model , CancellationToken token)
//        {
//            var headers = new System.Collections.Generic.Dictionary<string, string>();
//            headers.Add("lang", GlobalInfo.Lang);
//            headers.Add(_settings.SystemUrl.IntegrationApiKeyName, _settings.SystemUrl.IntegrationApiKeyValue);

//            var response = await this._httpClient.PostAsync(token, _settings.SystemUrl.SendEmail, model, headers: headers);
//            if (response == null ||
//                response.StatusCode == System.Net.HttpStatusCode.BadRequest ||
//                response.Content == null ||
//                string.IsNullOrEmpty(response.Content.ReadAsStringAsync().Result))
//            {
//                return false;
//            }
//            return true;
//        }
//    }
//}
