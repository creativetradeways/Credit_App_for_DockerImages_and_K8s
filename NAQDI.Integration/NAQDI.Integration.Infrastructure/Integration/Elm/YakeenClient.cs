using CREDIT.Core;
using CREDIT.Core.Dto.Integraion.Yakeen;
using CREDIT.Core.Helpers;
using CREDIT.Integration.Core.Entities.Logging;
using CREDIT.Integration.Infrastructure.Service;
using MediatR;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Text;

namespace CREDIT.Integration.Infrastructure.Integration.Elm
{
    public class YakeenClient : IYakeenClient
    {
        private readonly IHttpClient _httpClient;
        private readonly AppSettingsConfiguration _settings;
        public readonly IMediator _mediator;
        public YakeenClient(IHttpClient httpClient, AppSettingsConfiguration settings, IMediator mediator)
        {
            _httpClient = httpClient;
            _settings = settings;
            _mediator = mediator;
        }
        public async Task<YakeenBaseOutput<bool>> YakeenIBANVerificationAsync(CancellationToken token, string NationalId, string Iban, string channel, string lang)
        {
            var log = new YakeenIntegration
            {
                ClientId = NationalId,
                Method = "Yakeen-IBANVerificationAsync",
                Channel = channel,
                CreateDate = DateTime.Now
            };
            YakeenBaseOutput<bool> output = new YakeenBaseOutput<bool>();
            string Url = $"{_settings.YakeenSettings.YakeenProxyUrl}VerifyInsuredIban";

            log.QueryString = Url;
            var stopwatch = Stopwatch.StartNew();
            try
            {
                if (NationalId == null || Iban == null)
                {
                    output.errorDetails.errorTitle = "Missing data";
                    output.errorDetails.errorMessage = string.Format("Required parameters missing: NationalID {0} _ IBAN {1}", NationalId, Iban);
                    log.ErrorCode = output?.errorDetails?.errorCode.ToString();
                    log.ErrorDescription = output?.errorDetails?.errorMessage;

                    return output;
                }

                var requestBody = new
                {
                    NationalId = NationalId,
                    Iban = Iban,
                    Channel = channel,
                    Lang = lang
                };
                log.Request = JsonConvert.SerializeObject(requestBody);

                var base64Credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_settings.YakeenSettings.YakeenProxyUserName}:{_settings.YakeenSettings.YakeenProxyPassword}"));

                var response = await _httpClient.PostAsync(token, Url, requestBody,
                  base64Credentials,
                  authorizationMethod: "Basic");

                if (!response.IsSuccessStatusCode)
                {
                    output.errorDetails.errorCode = YakeenErrorCodes.YakeenError;
                    output.errorDetails.errorTitle = "Yakeen service error";
                    output.errorDetails.errorMessage = $"Yakeen service returned status code: {response.StatusCode}";
                    log.ErrorCode = output?.errorDetails?.errorCode.ToString();
                    log.ErrorDescription = output?.errorDetails?.errorMessage;

                    return output;
                }
                string stringContent = await response.Content.ReadAsStringAsync();

                log.Response = stringContent;
                if (string.IsNullOrEmpty(stringContent))
                {
                    output.errorDetails.errorCode = YakeenErrorCodes.NullResponse;
                    output.errorDetails.errorTitle = YakeenErrorCodes.NullResponse.ToString();
                    output.errorDetails.errorMessage = "YakeenIBANVerificationAsync is null";
                    log.ErrorCode = output?.errorDetails?.errorCode.ToString();
                    log.ErrorDescription = output?.errorDetails?.errorMessage;

                    return output;
                }

                YakeenBaseOutput<bool> responseObject = JsonConvert.DeserializeObject<YakeenBaseOutput<bool>>(stringContent);

                if (responseObject?.errorDetails?.errorCode == YakeenErrorCodes.TooManyRequests)
                {
                    output.errorDetails.errorCode = YakeenErrorCodes.TooManyRequests;
                    output.errorDetails.errorTitle = YakeenErrorCodes.TooManyRequests.ToString();
                    output.errorDetails.errorMessage = YakeenErrorCodes.TooManyRequests.ToString();
                    log.ErrorCode = output?.errorDetails?.errorCode.ToString();
                    log.ErrorDescription = output?.errorDetails?.errorMessage;
                    return output;
                }
                if (responseObject?.errorDetails?.errorCode == YakeenErrorCodes.InvalidFormateIban)
                {
                    output.errorDetails.errorCode = YakeenErrorCodes.InvalidFormateIban;
                    output.errorDetails.errorTitle = YakeenErrorCodes.InvalidFormateIban.ToString();
                    output.errorDetails.errorMessage = YakeenErrorCodes.InvalidFormateIban.ToString();
                    log.ErrorCode = output?.errorDetails?.errorCode.ToString();
                    log.ErrorDescription = output?.errorDetails?.errorMessage;
                    return output;
                }
                output.ResultItem = responseObject.ResultItem;
                output.RemainingCount = responseObject.RemainingCount;
                output.errorDetails.VerificationRetryAfterSecond = responseObject.errorDetails.VerificationRetryAfterSecond;
                output.errorDetails.isSuccess = true;
                output.errorDetails.errorTitle = YakeenErrorCodes.Success.ToString();
                output.errorDetails.errorMessage = YakeenErrorCodes.Success.ToString();
                log.ErrorCode = output?.errorDetails?.errorCode.ToString();
                log.ErrorDescription = output?.errorDetails?.errorMessage;
                return output;
            }
            catch (Exception ex)
            {
                output.errorDetails.errorCode = YakeenErrorCodes.ServiceException;
                output.errorDetails.errorTitle = YakeenErrorCodes.ServiceException.ToString();
                output.errorDetails.errorMessage = ex.ToString();
                log.ErrorCode = output?.errorDetails?.errorCode.ToString();
                log.ErrorDescription = output?.errorDetails?.errorMessage;
                log.InnerException = ex.InnerException?.ToString();
                return output;
            }
            finally
            {
                stopwatch.Stop();
                log.ServiceResponseTimeInSeconds = stopwatch.Elapsed.TotalSeconds.ToString();
                await _mediator.Publish(new IntegrationLogEvent(log), token);
            }
        }


        public async Task<List<IbanInfo>> GetInsuredIbanList(CancellationToken token, string nationalId, string lang)
        {
            List<IbanInfo> result = null;
            var stopwatch = Stopwatch.StartNew();

            var log = new YakeenIntegration
            {
                ClientId = nationalId,
                Method = "Yakeen-GetInsuredIbanList",
                CreateDate = DateTime.Now
            };

            try
            {
                if (string.IsNullOrEmpty(nationalId))
                {
                    log.ErrorCode = YakeenErrorCodes.MissingData.ToString();
                    log.ErrorDescription = "Required parameters missing: NationalID ";
                    return result;
                }

                string url = $"{_settings.YakeenSettings.YakeenProxyUrl}UserIbans?nationalId={Uri.EscapeDataString(nationalId)}";
                log.QueryString = url;

                var base64Credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_settings.YakeenSettings.YakeenProxyUserName}:{_settings.YakeenSettings.YakeenProxyPassword}"));
                var response = await _httpClient.GetAsync(token, url, base64Credentials, authorizationMethod: "Basic");

                if (!response.IsSuccessStatusCode)
                {
                    log.ErrorCode = YakeenErrorCodes.MissingData.ToString();
                    log.ErrorDescription = $"Response not success. Status Code: {response.StatusCode}";
                    return null;
                }

                string res = await response.Content.ReadAsStringAsync();
                log.Response = res;
                result = JsonConvert.DeserializeObject<List<IbanInfo>>(res);
                if (result == null || !result.Any())
                    return result;

                log.ErrorCode = YakeenErrorCodes.Success.ToString();
                log.ErrorDescription = "Success";
                return result;
            }
            catch (Exception ex)
            {
                log.ErrorCode = YakeenErrorCodes.ServiceException.ToString();
                log.ErrorDescription = ex.ToString();
                log.InnerException = ex.InnerException?.ToString();
                return result;
            }
            finally
            {
                stopwatch.Stop();
                log.ServiceResponseTimeInSeconds = stopwatch.Elapsed.TotalSeconds.ToString();
                await _mediator.Publish(new IntegrationLogEvent(log), token);
            }
        }


    }
}
