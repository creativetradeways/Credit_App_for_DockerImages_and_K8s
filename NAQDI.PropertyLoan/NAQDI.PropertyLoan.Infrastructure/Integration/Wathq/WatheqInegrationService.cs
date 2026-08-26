
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using NAQDI.PropertyLoan.Core.Dto.Integraion;
using NAQDI.PropertyLoan.Core.Enum;
using NAQDI.PropertyLoan.Core.Helpers;
using NAQDI.PropertyLoan.Core.UnitOfWork;
using NAQDI.PropertyLoan.Core;
using NAQDI.PropertyLoan.Core.Inegration.Aqar;
using NAQDI.PropertyLoan.Core.Dto.Integraion.Aqary;
using NAQDI.PropertyLoan.Core.Entities.Logs.Aqar;
using NAQDI.PropertyLoan.Core.Entities.Aqar; 
using NAQDI.PropertyLoan.Core.Inegration.Wathq;
using NAQDI.PropertyLoan.Core.Dto.Integraion.Wathq;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Lookups;

namespace NAQDI.PropertyLoan.Infrastructure.Integration.Wathq
{
    public class WatheqInegrationService : IWatheqInegrationService
    {
        private readonly IHttpClient _httpClient;
        private readonly IUtilities _utilities;
        private readonly IUnitOfWorkLog _unitOfWorkLog;
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppSettingsConfiguration _settings;

        public WatheqInegrationService(IHttpClient httpClient, IUtilities utilities, IUnitOfWorkLog unitOfWorkLog,
           AppSettingsConfiguration settings)
        {
            _httpClient = httpClient;
            _utilities = utilities;
            _unitOfWorkLog = unitOfWorkLog;
            _settings = settings;
        }


        public ServiceDto<WatheqResponseDto> CheckSaqStatus(WatheqRequestDto request, string UserId, string Channel)
        {
            var log = new WatheqIntegration();
            log.UserIp = _utilities.GetUserIp();
            log.ServerIp = _utilities.GetServerIp();
            log.UserAgent = _utilities.GetUserAgent();
            log.CreateDate = DateTime.Now;
            ServiceDto<WatheqResponseDto> output = new ServiceDto<WatheqResponseDto>();
            try
            {
                log.Request = JsonConvert.SerializeObject(request);
                log.Method = "CheckSaqStatus";
                log.CreateUser = UserId;
                log.Channel = Channel;
                log.ServiceUrl = _settings.WatheqSettings.ServiceUrl;
                _utilities.InitiateSslTrust();
                if (_settings.AqarSettings.IsFakeData)
                {
                    FillWatheqResponseDtoWithFakeData(output);
                    output.ErrorCode = ServiceDto<WatheqResponseDto>.ErrorCodes.Success;
                    return output;
                }

                Task<HttpResponseMessage> postTask = _httpClient.PostAsync(_settings.WatheqSettings.ServiceUrl, request);
                DateTime dtBeforeCalling = DateTime.Now;
                postTask.Wait();
                DateTime dtAfterCalling = DateTime.Now;
                log.ServiceResponseTimeInSeconds = dtAfterCalling.Subtract(dtBeforeCalling).Seconds.ToString();
                
                HttpResponseMessage response = postTask.Result;
                if (response == null)
                {
                    SetErrorForLogAndOutput(log, output, "response is null",
                        ServiceDto<WatheqResponseDto>.ErrorCodes.NullResponse);
                    return output;
                }
                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    SetErrorForLogAndOutput(log, output, "Service returned bad request.",
                        ServiceDto<WatheqResponseDto>.ErrorCodes.ServiceError);
                    return output;
                }
                if (response.Content == null)
                {
                    SetErrorForLogAndOutput(log, output, "response.Content is Null",
                        ServiceDto<WatheqResponseDto>.ErrorCodes.NullResponse);
                    output.ErrorCode = ServiceDto<WatheqResponseDto>.ErrorCodes.NullResponse;
                    return output;
                }
                if (string.IsNullOrEmpty(response.Content.ReadAsStringAsync().Result))
                {
                    log.Response = JsonConvert.SerializeObject(response);
                    SetErrorForLogAndOutput(log, output, "response.Content.ReadAsStringAsync().Result is null",
                        ServiceDto<WatheqResponseDto>.ErrorCodes.NullResponse);
                    return output;
                }

                log.Response = response.Content.ReadAsStringAsync().Result;
                var responseModel = JsonConvert.DeserializeObject(log.Response);
                var watheq_Response = JsonConvert.DeserializeObject<WatheqResponseDto>(response.Content.ReadAsStringAsync().Result);
                output.Output = watheq_Response;
                output.ErrorCode = ServiceDto<WatheqResponseDto>.ErrorCodes.Success;
                output.ErrorDescription = "Success";
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = output.ErrorDescription;
                _unitOfWorkLog.WatheqIntegrationLoq.AddAsync(log);
                return output;
            }
            catch (Exception ex)
            {
                output.ErrorCode = ServiceDto<WatheqResponseDto>.ErrorCodes.ServiceException;
                output.ErrorDescription = ex.ToString();
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = ex.ToString();
                _unitOfWorkLog.WatheqIntegrationLoq.AddAsync(log);
                return output;
            }
        }

        private void SetErrorForLogAndOutput(WatheqIntegration log, ServiceDto<WatheqResponseDto> output,
            string errorDescription, ServiceDto<WatheqResponseDto>.ErrorCodes errorCode)
        {
            output.ErrorCode = errorCode;
            output.ErrorDescription = errorDescription;

            log.ErrorCode = output.ErrorCode.ToString();
            log.ErrorDescription = output.ErrorDescription;
            
            _unitOfWorkLog.WatheqIntegrationLoq.AddAsync(log);
        }

        private void FillWatheqResponseDtoWithFakeData(ServiceDto<WatheqResponseDto> output)
        {
            output.Output = new WatheqResponseDto
            {
                CourtDetails = new CourtDetailDto
                {
                    DeedSource = "كتابة العدل الأولى بجدة",
                    DeedCity = "جدة"
                },
                DeedDetails = new DeedDetailDto
                {
                    DeedNumber = "2323425XXXX",
                    DeedSerial = "2145xx",
                    DeedDate = "1434-5-15",
                    DeedText = null
                },
                DeedStatus = "active",
                DeedInfo = new DeedInfoDto
                {
                    DeedArea = 602,
                    DeedAreaText = "602.1 متر مربع",
                    IsRealEstateConstrained = false,
                    IsRealEstateHalted = false,
                    IsRealEstateMortgaged = false,
                    IsRealEstateTestamented = false
                },
                OwnerDetails = new List<OwnerDetailDto> {
                               new OwnerDetailDto
                               {
                                OwnerName = "محمد خالد محمد ال محمد",
                                BirthDate = { },
                                IdNumber = "109479xxxx",
                                IdType = "1",
                                IdTypeText = "سجل مدني",
                                OwnerType = "Personal",
                                Nationality = "سعودي",
                                OwningArea = 150,
                                OwningAmount = 25,
                                Constrained = 0,
                                Halt = 0,
                                Pawned = 0,
                                Testament = 0
                              }
                        },
                DeedLimitsDetails = new DeedLimitsDetailDto
                {
                    NorthLimitName = "قطعه",
                    NorthLimitDescription = "رقم 318",
                    NorthLimitLength = 27,
                    NorthLimitLengthChar = "سبعة وعشرون متر",
                    SouthLimitName = "قطعه",
                    SouthLimitDescription = "رقم 344",
                    SouthLimitLength = 27,
                    SouthLimitLengthChar = "سبعة وعشرون متر",
                    EastLimitName = "شارع",
                    EastLimitDescription = "بعرض 12 متر",
                    EastLimitLength = 22.6F,
                    EastLimitLengthChar = "اثنين وعشرون متر وستون سنتمتر",
                    WestLimitName = "قطعه",
                    WestLimitDescription = "رقم 876",
                    WestLimitLength = 22,
                    WestLimitLengthChar = "اثنين وعشرون متر"
                },
                RealEstateDetails = new RealEstateDetailDto
                {
                    DeedSerial = "123233xx",
                    RegionCode = "4",
                    RegionName = "القصيم",
                    CityCode = 37528,
                    CityName = "جدة",
                    RealEstateTypeName = null,
                    LandNumber = "8443",
                    PlanNumber = "3 / 491 / ع / ت",
                    Area = 602.1M,
                    AreaText = "ستمائة و اثنين متر مربعا وعشره سنتمترا مربعا",
                    DistrictCode = 37165,
                    DistrictName = "النهضة",
                    LocationDescription = "قطعة الارض  8443 مخطط 3 / 491",
                    Constrained = 0,
                    Halt = 0,
                    Pawned = 0,
                    Testament = 0,
                    IsNorthRiyadhExceptioned = 0,
                    RealEstateBorderDetails = new RealEstateBorderDetailDto
                    {
                        NorthLimitDescription = "رقم 234",
                        NorthLimitLength = 27,
                        NorthLimitLengthChar = "سبعة وعشرون متر",
                        SouthLimitDescription = "رقم 453",
                        SouthLimitLength = 27,
                        SouthLimitLengthChar = "سبعة وعشرون متر",
                        EastLimitDescription = "بعرض 12 م",
                        EastLimitLength = "22ز6",
                        EastLimitLengthChar = "اثنين وعشرون متر وستون سنتمتر",
                        WestLimitDescription = "رقم 123",
                        WestLimitLength = 22,
                        WestLimitLengthChar = "اثنين وعشرون متر"
                    }
                }

            };
        }
    }
}

