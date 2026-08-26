
//using System.Threading.Tasks;
//using System.Threading;
//using CREDIT.Auth.Core.Helpers;
//using CREDIT.Auth.Core;
//using CREDIT.Auth.Core.Dto.SMS;
//using CREDIT.Auth.Core.Global;
//using Newtonsoft.Json;

//namespace CREDIT.Auth.Infrastructure.Helpers
//{
//    public class AuthSmsNotification : IAuthSmsNotification
//    {
//        private readonly IHttpClient _httpClient;
//        private readonly AuthAppSettingsConfiguration _settings;
//        public AuthSmsNotification(IHttpClient httpClient, AuthAppSettingsConfiguration settings)
//        {
//            _httpClient = httpClient;
//            _settings = settings;
//        }
//        public async Task<bool> SendSmsAsync(AuthSMSRequestDTO model, CancellationToken token)
//        {
//            try
//            {
//                var headers = new System.Collections.Generic.Dictionary<string, string>();
//                headers.Add("lang", GlobalInfo.lang);
//                headers.Add(_settings.SystemUrl.IntegrationApiKeyName, _settings.SystemUrl.IntegrationApiKeyValue);

//                var x = JsonConvert.SerializeObject(model);
//                var response = await this._httpClient.PostAsync(token, _settings.SystemUrl.SendSms, model, headers: headers);
//                if (response == null ||
//                    response.StatusCode == System.Net.HttpStatusCode.BadRequest ||
//                    response.StatusCode == System.Net.HttpStatusCode.Unauthorized ||
//                    response.Content == null ||
//                    string.IsNullOrEmpty(response.Content.ReadAsStringAsync().Result))
//                {
//                    return false;
//                }
//                return true;
//            }
//            catch (System.Exception ex)
//            {
//                Serilog.Log.Error(ex, ex.ToString());
//                throw;
//            }
//        }

//    }
//}
