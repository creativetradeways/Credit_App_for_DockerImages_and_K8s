using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.InPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using CREDIT.Integration.Core.Entities.Logging;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core.Inegration;
using CREDIT.Integration.Core.UnitOfWork;
using CREDIT.Integration.Infrastructure.Service;
using MediatR;
using Newtonsoft.Json;

namespace CREDIT.Integration.Infrastructure.Integration.Elm
{
    public class YakeenWebClient : IYakeenWebClient
    {
        public readonly IMediator _mediator;
        private readonly IUnitOfWork unitOfWork;
        //private readonly IHttpClient httpClient;
        private readonly AppSettingsConfiguration settings;
        private readonly IUtilities _utilities;
        private readonly IYakeenHttp _yakeenHttp;
        private readonly IYakeenLoginHttp _yakeenLoginHttp;

        public YakeenWebClient(IMediator mediator,
            //IHttpClient httpClient,
            AppSettingsConfiguration settings,
            IUnitOfWork unitOfWork,
            IUtilities utilities,
            IYakeenHttp yakeenHttp,
            IYakeenLoginHttp yakeenLoginHttp)
        {
            this._mediator = mediator;
            //this.httpClient = httpClient;
            this.settings = settings;
            this.unitOfWork = unitOfWork;
            _utilities = utilities;
            _yakeenHttp = yakeenHttp;
            _yakeenLoginHttp = yakeenLoginHttp;
        }
        private async Task<string> GetToken(CancellationToken token)
        {
            var lastActiveToken = await unitOfWork.YakeenToken.GetLastActive24HToken(token);
            if (lastActiveToken is null)
            {
                var yakeenToken = await YakeenLogin(token);
                if (yakeenToken != null)
                    return yakeenToken.access_token;
            }
            else
            {
                return lastActiveToken.Token;
            }
            return string.Empty;
        }

        public YakeenAddressResponseModel GetYakeenAddress(CancellationToken token, YakeenInfoRequestModel request, ref YakeenIntegration log)
        {
            log.Request = JsonConvert.SerializeObject(request);
            var response = new YakeenAddressResponseModel
            {
                ClientAdditionalNumber = 1,
                ClientBuildingNo = 0,
                ClientCity = "ryad",
                ClientCityCode = "02",
                ClientDistrict = "test",
                ClientStreet = "test",
                ClientUnitNo = 2,
                ClientZipCode = 1234
            };
            log.Response = JsonConvert.SerializeObject(response);
            //unitOfWorkLog.YakeenIntegration.AddAsync(log , token);
            //unitOfWorkLog.CompleteAsync(token);
            _mediator.Publish(new IntegrationLogEvent(log), token);
            return response;
        }

        public YakeenClientInfoResponseModel GetYakeenClientData(CancellationToken token, YakeenInfoRequestModel request, ref YakeenIntegration log)
        {
            log.Request = JsonConvert.SerializeObject(request);
            var response = new YakeenClientInfoResponseModel
            {
                ClientIdExpiryDate = "11/11/2030",
                ClientIdIssuePlace = "test",
                ClientIdIssuePlaceCode = "1",
                FirstNameAr = "test",
                LastNameAr = "test",
                FirstNameEn = "test",
                LastNameEn = "test",
                MiddelNameAr = "test",
                MiddelNameEn = "test",
                NationalityCode = "101",
                SocialStatusCode = "1",
                ClientIDTypeCode = 1,
                ClientDateOfBirth = request.BirthDate,
                ClientId = request.ClientId
            };
            log.Response = JsonConvert.SerializeObject(response);
            _mediator.Publish(new IntegrationLogEvent(log), token);
            //unitOfWorkLog.YakeenIntegration.AddAsync(log,token);
            //unitOfWorkLog.CompleteAsync(token);
            return response;
        }

        private async Task<YakeenLoginResponseDTO> YakeenLogin(CancellationToken token)
        {
            var yakeenHeader = new YakeenHeader();
            YakeenIntegration log = new YakeenIntegration()
            {
                CreateDate = DateTime.Now,
                Method = "YakeenLogin",
                UserAgent = _utilities.GetUserAgent(),
                ServerIP = _utilities.GetServerIP()
            };
            //ServiceLoginDTO loginDTO = new ServiceLoginDTO()
            //{
            //    Password = settings.YakeenSettings.Password, 
            //    Username = settings.YakeenSettings.Username,
            //};
            //var jsondmodel = JsonConvert.SerializeObject(loginDTO);
            //log.Request = jsondmodel;
            //YakeenLoginResponseDTO mainresponse = null;
            //var response = await httpClient.GetAsync(token , settings.YakeenSettings.LoginURL, null,null, yakeenHeader.loginheaders);
            
            
            //var response = await _yakeenHttp.YakeenLogin(token);
            var response = await _yakeenLoginHttp.YakeenLogin(settings.YakeenSettings.appid,settings.YakeenSettings.appkey, settings.YakeenSettings.Username, settings.YakeenSettings.Password, token);
          
            
            
            //var stringresponse = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                //mainresponse = JsonConvert.DeserializeObject<YakeenLoginResponseDTO>(stringresponse);
                log.ErrorCode = "success";
                await unitOfWork.YakeenToken.AddAsync(new YakeenToken()
                {
                    CreationDate = DateTime.Now,
                    IsActive = true,
                    Token = response?.Content?.access_token
                }, token);
                await unitOfWork.CompleteAsync(token);
            }
            else
            {
                log.ErrorCode = "Authentication Yakeen Failed";
            }
            log.Response = JsonConvert.SerializeObject(response?.Content);
            await _mediator.Publish(new IntegrationLogEvent(log), token);
            // await unitOfWorkLog.YakeenIntegration.AddAsync(log,token);
            //await unitOfWorkLog.CompleteAsync(token);
            return response?.Content;
        }


        public async Task<YakeenSaudiOrNonSauidiByNinOutPutDTO> SaudiByNin(CancellationToken t, SaudiByNinRequestDTO model)
        {
            string token = await GetToken(t);
            YakeenSaudiOrNonSauidiByNinOutPutDTO result = null;
            //var url = settings.YakeenSettings.BaseURL +"?nin="+ model.nin +"&dateString="+ model.dateString ;            
            var response = await _yakeenHttp.SaudiByNin(model.nin, model.dateString, settings.YakeenSettings.appid,
                settings.YakeenSettings.appkey,
                settings.YakeenSettings.usagecode,
                settings.YakeenSettings.saudisServiceidentifier, "Bearer " + token, model.nin);

            if (response.IsSuccessStatusCode)
                result = response?.Content;

            return result;
        }

        public async Task<YakeenSaudiOrNonSauidiByNinOutPutDTO> NonSaudiByIqama(CancellationToken t, NonSaudiByNinRequestDTO model)
        {
            string token = await GetToken(t);
            YakeenSaudiOrNonSauidiByNinOutPutDTO result = null;

            var response = await _yakeenHttp.NonSaudiByIqama(model.iqama, model.birthDateG,
                settings.YakeenSettings.appid,
                settings.YakeenSettings.appkey,
                settings.YakeenSettings.usagecode,
                settings.YakeenSettings.nonSaudisServiceidentifier,  "Bearer " + token, model.iqama);

            if (response.IsSuccessStatusCode)
            {
                Serilog.Log.Information("Yakeen api response: " + response.Content);
                result = response?.Content;

            }
            return result;
        }

        public async Task<PersonNationalAddressInfoOutPutDTO> SaudiByAddressNin(CancellationToken t, SaudiByNinRequestDTO model)
        {
            //var YakeenHeader = new YakeenHeader();
            //YakeenHeader.headers.Add("service-identifier", "3b0ce334-cd94-4e74-a224-9ae3fd56ad0f");
            //YakeenHeader.headers.Add("operator-id", model.nin);
            string token = await GetToken(t);
            //YakeenHeader.headers.Add("authorization", "Bearer " + token);
            PersonNationalAddressInfoOutPutDTO result = null;
            //var url = settings.YakeenSettings.BaseURL + "?nin=" + model.nin + "&dateString=" + model.dateString;
            //var response = await httpClient.GetAsync(t, url, token, YakeenHeader.headers);
            var response = await _yakeenHttp.SaudiAddressByNin(model.nin, model.dateString, settings.YakeenSettings.appid,
                settings.YakeenSettings.appkey,
                settings.YakeenSettings.usagecode,
                settings.YakeenSettings.saudisAddressServiceidentifier, "Bearer " + token, model.nin);

            //var stringresponse = await response.Content.ReadAsStringAsync();

            //string stringresponse = response.Content.ToString();

            //if (response.StatusCode == System.Net.HttpStatusCode.OK)
            //{
            //	Serilog.Log.Information("Yakeen api response: " + stringresponse);
            //	result = JsonConvert.DeserializeObject<PersonNationalAddressInfoOutPutDTO>(stringresponse);
            //}

            result = response.Content;
            if (result == null)
            {
                throw new AppException(Core.Enum.ExceptionEnum.EmptyResponse, "Failed to deserialize Yakeen API response.");
            }

            return result;

        }

        public async Task<PersonNationalAddressInfoOutPutDTO> NonSaudiAddressByNin(CancellationToken t, NonSaudiByNinRequestDTO model)
        {

            string authToken = await GetToken(t);
            if (string.IsNullOrEmpty(authToken))
            {
                throw new AppException(Core.Enum.ExceptionEnum.EmptyResponse, "Failed to retrieve Yakeen authentication token.");
            }
            var response = await _yakeenHttp.NonSaudiAddressByNin(model.iqama, model.birthDateG, settings.YakeenSettings.appid,
                settings.YakeenSettings.appkey,
                settings.YakeenSettings.nonSaudisAddressServiceidentifier,
                settings.YakeenSettings.usagecode,
                model.iqama,
                "Bearer " + authToken
            );
            if (response.IsSuccessStatusCode)
            {
                var result = response.Content;
                if (result == null)
                {
                    throw new AppException(Core.Enum.ExceptionEnum.EmptyResponse, "Failed to deserialize Yakeen API response.");
                }

                return result;
            }
            else
            {
                string errorContent = response.Error.Content;
                throw new AppException(Core.Enum.ExceptionEnum.YakeenAddressNotFound, $"Yakeen API error: {response.StatusCode} - {errorContent}");
            }
        }
    }
}

