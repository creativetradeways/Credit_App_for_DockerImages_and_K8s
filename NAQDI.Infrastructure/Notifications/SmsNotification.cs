//using CREDIT.Core;
//using CREDIT.Core.Helpers;
//using CREDIT.Core.Notifications;
//using System.Threading.Tasks;
//using CREDIT.Core.Dto.Integraion.Email;
//using CREDIT.Core.Dto.Integraion.SMS;
//using CREDIT.Core.Global;
//using System.Threading;

//namespace CREDIT.Infrastructure.Notifications
//{
//    public class SmsNotification : ISmsNotification
//    {
//        private readonly IHttpClient _httpClient;
//        private readonly AppSettingsConfiguration _settings;
//        public SmsNotification(IHttpClient httpClient, AppSettingsConfiguration settings)
//        {
//            _httpClient = httpClient;
//            _settings = settings;
//        }
//        public async Task<bool> SendSmsAsync(SmsRequestDto model, CancellationToken token)
//        {
//            try
//            {
//                var headers = new System.Collections.Generic.Dictionary<string, string>();
//                headers.Add("lang", GlobalInfo.Lang);
//                headers.Add(_settings.SystemUrl.IntegrationApiKeyName, _settings.SystemUrl.IntegrationApiKeyValue);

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
