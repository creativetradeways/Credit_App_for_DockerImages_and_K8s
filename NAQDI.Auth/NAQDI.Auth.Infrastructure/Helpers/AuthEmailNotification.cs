 
//using Newtonsoft.Json;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Text.Json.Nodes;
//using System.Threading.Tasks; 
//using System.Threading;
//using CREDIT.Auth.Core;
//using CREDIT.Auth.Core.Helpers;
//using CREDIT.Auth.Core.Global;
//using CREDIT.Auth.Core.Dto.Email.Input;

//namespace CREDIT.Auth.Infrastructure.Helpers
//{
//    public class AuthEmailNotification : IAuthEmailNotification
//    {
//        private readonly IHttpClient _httpClient;
//        private readonly AuthAppSettingsConfiguration _settings;
//        public AuthEmailNotification(IHttpClient httpClient, AuthAppSettingsConfiguration settings)
//        {
//            _httpClient = httpClient;
//            _settings = settings;
//        }
//        public async Task<bool> SendMailAsync(AuthSendEmailInputDto model , CancellationToken token)
//        {
//            var headers = new System.Collections.Generic.Dictionary<string, string>();
//            headers.Add("lang", GlobalInfo.lang);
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
