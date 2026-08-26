using CREDIT.Core.Entities.Users;
using CREDIT.Core.Inegration.Sayarah;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks; 
using CREDIT.Core;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.UnitOfWork;
using CREDIT.Core.Helpers;
using Microsoft.Extensions.Logging.Abstractions;
using CREDIT.Core.Enum;
using CREDIT.Core.Dto.Integraion;
using CREDIT.Core.Dto.Integraion.Sayarah;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Logs.Logging;
using System.Threading;
using MediatR;
using CREDIT.Infrastructure.Service.Log;

namespace CREDIT.Infrastructure.Integration.Sayarah
{
    public class SayarahInegrationService : ISayarahInegrationService
    {
        private readonly IHttpClient _httpClient;
        private readonly IUtilities _utilities; 
        private readonly AppSettingsConfiguration _settings;
        public readonly IMediator _mediator;
        public SayarahInegrationService(IHttpClient httpClient, IUtilities utilities,  
           AppSettingsConfiguration settings, IMediator mediator)
        {
            _httpClient = httpClient;
            _utilities = utilities; 
            _settings = settings;
            this._mediator = mediator;
        }

        public ServiceDto<AmountTransferResponseDto> AmountTransferNotification(AmountTransferRequestDto request, string ExternalId, string UserId, string Channel, CancellationToken token)
        {
            var log = new SayarahIntegration();
            log.UserIp = _utilities.GetUserIp();
            log.ServerIp = _utilities.GetServerIp();
            log.UserAgent = _utilities.GetUserAgent();
            log.CreateDate = DateTime.Now;
            ServiceDto<AmountTransferResponseDto> output = new ServiceDto<AmountTransferResponseDto>();
            try
            {
                log.ReferenceId = request.ReferenceId;
                log.ExternalId = ExternalId;
                log.Request = JsonConvert.SerializeObject(request);
                log.Method = "AmountTransferNotification";
                log.CreateUser = UserId;
                log.Channel = Channel;
                log.ServiceUrl = _settings.SayarahSettings.AmountTransferNotificationServiceUtl;
                _utilities.InitiateSslTrust();
                Task<HttpResponseMessage> postTask = _httpClient.PostAsync(token , _settings.SayarahSettings.AmountTransferNotificationServiceUtl, request);

                DateTime dtBeforeCalling = DateTime.Now;
                postTask.Wait();
                DateTime dtAfterCalling = DateTime.Now;
                log.ServiceResponseTimeInSeconds = dtAfterCalling.Subtract(dtBeforeCalling).Seconds.ToString();
                HttpResponseMessage response = postTask.Result;
                if (response == null)
                {
                    output.ErrorCode = ServiceDto<AmountTransferResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response is null";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    _mediator.Publish(new NqdiLogEvent
                    {
                        Log = log
                    }, token);
                    return output;
                }
                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    output.ErrorCode = ServiceDto<AmountTransferResponseDto>.ErrorCodes.ServiceError;
                    output.ErrorDescription = "Service returned bad request.";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    _mediator.Publish(new NqdiLogEvent
                    {
                        Log = log
                    }, token);
                    return output;
                }
                if (response.Content == null)
                {
                    output.ErrorCode = ServiceDto<AmountTransferResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response.Content is Null";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    log.Response = JsonConvert.SerializeObject(response);
                    _mediator.Publish(new NqdiLogEvent
                    {
                        Log = log
                    }, token);
                    return output;
                }
                if (string.IsNullOrEmpty(response.Content.ReadAsStringAsync(token).Result))
                {
                    output.ErrorCode = ServiceDto<AmountTransferResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response.Content.ReadAsStringAsync().Result is null";
                    log.ErrorCode = output.ErrorCode.ToString(); ;
                    log.ErrorDescription = output.ErrorDescription;
                    log.Response = JsonConvert.SerializeObject(response);
                    _mediator.Publish(new NqdiLogEvent
                    {
                        Log = log
                    }, token);
                    return output;
                }
                log.Response = response.Content.ReadAsStringAsync(token).Result;
                var responseModel = JsonConvert.DeserializeObject(log.Response);
                var fundingServiceResponse = JsonConvert.DeserializeObject<AmountTransferResponseDto>(response.Content.ReadAsStringAsync().Result);
                if (fundingServiceResponse != null && fundingServiceResponse.Errors != null &&
                    fundingServiceResponse.Errors.Count > 0)
                {
                    StringBuilder servcieErrors = new StringBuilder();
                    StringBuilder servcieErrorsCodes = new StringBuilder();
                    foreach (var error in fundingServiceResponse.Errors)
                    {
                        servcieErrors.AppendLine("Error Code: " + error.Code + " and the error message : " + error.Message);
                        servcieErrorsCodes.AppendLine(error.Code);
                    }

                    output.ErrorCode = ServiceDto<AmountTransferResponseDto>.ErrorCodes.ServiceError;
                    output.ErrorDescription = "Funding Service response error is : " + servcieErrors.ToString();
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    _mediator.Publish(new NqdiLogEvent { Log = log }, token);
                    return output;
                }
                output.Output = fundingServiceResponse;
                output.ErrorCode = ServiceDto<AmountTransferResponseDto>.ErrorCodes.Success;
                output.ErrorDescription = "Success";
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = output.ErrorDescription;
                _mediator.Publish(new NqdiLogEvent { Log = log }, token);
                return output;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.ToString());

                output.ErrorCode = ServiceDto<AmountTransferResponseDto>.ErrorCodes.ServiceException;
                output.ErrorDescription = ex.ToString();
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = ex.ToString();
                _mediator.Publish(new NqdiLogEvent { Log = log }, token);
                return output;
            }
        }

        public ServiceDto<CarInformationResponseDto> GetCarInformationService(CarInformationRequestDto request, string ExternalId, string UserId, string Channel, CancellationToken token)
        {
            SayarahIntegration log = CreateSayarahIntegrationLog(request, ExternalId, UserId, Channel);

            ServiceDto<CarInformationResponseDto> output = new ServiceDto<CarInformationResponseDto>();
            try
            {
                _utilities.InitiateSslTrust();
                if (_settings.SayarahSettings.IsFakeData)
                {
                    CreateCarInformationResponseDtoWithFakeData(request, output);
                    output.ErrorCode = ServiceDto<CarInformationResponseDto>.ErrorCodes.Success;
                    return output;
                }

                Task<HttpResponseMessage> postTask = _httpClient.PostAsync(token , _settings.SayarahSettings.GetCarInformationServiceUrl, request);
                DateTime dtBeforeCalling = DateTime.Now;
                postTask.Wait();
                DateTime dtAfterCalling = DateTime.Now;
                log.ServiceResponseTimeInSeconds = dtAfterCalling.Subtract(dtBeforeCalling).Seconds.ToString();
                HttpResponseMessage response = postTask.Result;
                if (response == null)
                {
                    SetOutputAndLogError(log, output, "response is null",
                        ServiceDto<CarInformationResponseDto>.ErrorCodes.NullResponse);
                    _mediator.Publish(new NqdiLogEvent { Log = log }, token);
                    return output;
                }
                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    SetOutputAndLogError(log, output, "Service returned bad request.",
                        ServiceDto<CarInformationResponseDto>.ErrorCodes.ServiceError);
                    _mediator.Publish(new NqdiLogEvent { Log = log }, token);
                    return output;
                }
                if (response.Content == null)
                {
                    log.Response = JsonConvert.SerializeObject(response);
                    SetOutputAndLogError(log, output, "response.Content is Null",
                        ServiceDto<CarInformationResponseDto>.ErrorCodes.NullResponse);
                    _mediator.Publish(new NqdiLogEvent { Log = log }, token);
                    return output;
                }
                if (string.IsNullOrEmpty(response.Content.ReadAsStringAsync().Result))
                {
                    log.Response = JsonConvert.SerializeObject(response);
                    SetOutputAndLogError(log, output, "response.Content.ReadAsStringAsync().Result is null",
                        ServiceDto<CarInformationResponseDto>.ErrorCodes.NullResponse);
                    _mediator.Publish(new NqdiLogEvent { Log = log }, token);
                    return output;
                }
                log.Response = response.Content.ReadAsStringAsync(token).Result;
                var responseModel = JsonConvert.DeserializeObject(log.Response);
                var sarayah_Response = JsonConvert.DeserializeObject<CarInformationResponseDto>(response.Content.ReadAsStringAsync().Result);
                if (sarayah_Response != null && sarayah_Response.Errors != null &&
                    sarayah_Response.Errors.Count > 0)
                {
                    StringBuilder servcieErrors = new StringBuilder();
                    StringBuilder servcieErrorsCodes = new StringBuilder();
                    foreach (var error in sarayah_Response.Errors)
                    {
                        servcieErrors.AppendLine("Error Code: " + error.Code + " and the error message : " + error.Message);
                        servcieErrorsCodes.AppendLine(error.Code);
                    }

                    SetOutputAndLogError(log, output, "Funding Service response error is : " + servcieErrors.ToString(),
                        ServiceDto<CarInformationResponseDto>.ErrorCodes.ServiceError);
                    _mediator.Publish(new NqdiLogEvent { Log = log }, token);
                    return output;
                }
                output.Output = sarayah_Response;
                SetOutputAndLogError(log, output, "Success",
                    ServiceDto<CarInformationResponseDto>.ErrorCodes.Success);                
                _mediator.Publish(new NqdiLogEvent { Log = log }, token);
                return output;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.ToString());

                SetOutputAndLogError(log, output, ex.ToString(),
                    ServiceDto<CarInformationResponseDto>.ErrorCodes.ServiceException);                
                _mediator.Publish(new NqdiLogEvent { Log = log }, token);
                return output;
            }
        }

        private static void SetOutputAndLogError(SayarahIntegration log, ServiceDto<CarInformationResponseDto> output,
            string errorDescription, ServiceDto<CarInformationResponseDto>.ErrorCodes errorCode)
        {
            output.ErrorCode = ServiceDto<CarInformationResponseDto>.ErrorCodes.NullResponse;
            output.ErrorDescription = "response is null";
            log.ErrorCode = output.ErrorCode.ToString();
            log.ErrorDescription = output.ErrorDescription;
        }

        private static void CreateCarInformationResponseDtoWithFakeData(CarInformationRequestDto request, ServiceDto<CarInformationResponseDto> output)
        {
            output.Output = new CarInformationResponseDto
            {
                QuotationDate = DateTime.Now,
                QuotationExpiryDate = DateTime.Now.AddYears(1),
                QuotationNo = "14522586",
                ReferenceId = request.ReferenceId,
                StatusCode = StatusCodeEnum.Success,
                VehicleDetails = new List<VehicleDetailDto>
                        {
                            new VehicleDetailDto
                            {
                               DeductibleValue =100,
                               VehicleAxleWeight= 20000,
                               VehicleBodyTypeCode = "1",
                               VehicleChassisNumber ="1",
                               Attachment=null,
                               VehicleCylinders = 1,
                               VehicleEngineSizeCode=1,
                               VehicleId = 4010,
                               VehicleIdTypeCode=1,
                               VehicleLoad = 1  ,
                               VehicleMajorColorCode=1,
                               VehicleMakerCode=1,
                               VehicleMileage= 1,
                               VehicleMileageExpectedAnnualCode=1,
                               VehicleModelCode=1,
                               VehicleModelYear= 2010,
                               VehicleModification= true ,
                               VehicleOwnerName ="user" ,
                               VehicleOwnerTransfer = true ,
                               VehicleModificationDetails="test details",
                               VehicleRegExpiryDate="11-11-1432",
                               VehicleRegPlaceCode=1,
                               VehicleTransmissionTypeCode=1,
                               VehicleUseCode=1,
                               VehicleValue=130000,
                               VehicleWeight = 1000,
                               VehicleMajorColor="red" ,
                               VehicleMaker ="BMW",
                               //VehicleMakerLogo ="https://www.hdwallpaper.nu/wp-content/uploads/2015/02/url1.jpg",
                               //VehiclePicture ="https://www.hdwallpaper.nu/wp-content/uploads/2015/02/url1.jpg",
                               VehicleModel="HTY",
                               VehicleRegPlace ="Alriad",
                                VehicleSpecifications = new List<VehicleSpecificationDto> {new VehicleSpecificationDto
                               {
                                   VehicleSpecificationCode = 1,
                               },new VehicleSpecificationDto
                               {
                                   VehicleSpecificationCode = 2,
                               },
                               new VehicleSpecificationDto
                               {
                                   VehicleSpecificationCode = 4,
                               }},

                                VehicleFuel = "Benzene"
                            },
                            new VehicleDetailDto
                            {
                                  DeductibleValue =100,
                               VehicleAxleWeight= 20000,
                               VehicleBodyTypeCode = "1",
                               VehicleChassisNumber ="1",
                               Attachment=null,
                               VehicleCylinders = 1,
                               VehicleEngineSizeCode=1,
                               VehicleId = 4011,
                               VehicleIdTypeCode=1,
                               VehicleLoad = 1  ,
                               VehicleMajorColorCode=1,
                               VehicleMakerCode=1,
                               VehicleMileage= 1,
                               VehicleMileageExpectedAnnualCode=1,
                               VehicleModelCode=1,
                               VehicleModelYear= 2010,
                               VehicleModification= true ,
                               VehicleOwnerName ="user" ,
                               VehicleOwnerTransfer = true ,
                               VehicleModificationDetails="test details",
                               VehicleRegExpiryDate="11-11-1432",
                               VehicleRegPlaceCode=1,
                               VehicleTransmissionTypeCode=1,
                               VehicleUseCode=1,
                               VehicleValue=17500,
                               VehicleWeight = 1000,
                               VehicleMajorColor="red" ,
                               VehicleMaker ="BMW",
                               //VehicleMakerLogo ="https://www.hdwallpaper.nu/wp-content/uploads/2015/02/url1.jpg",
                               //VehiclePicture ="https://www.hdwallpaper.nu/wp-content/uploads/2015/02/url1.jpg",
                               VehicleModel="HTY",
                               VehicleRegPlace ="Alriad",

                                VehicleSpecifications = new List<VehicleSpecificationDto> {new VehicleSpecificationDto
                               {
                                   VehicleSpecificationCode = 3,
                               },new VehicleSpecificationDto
                               {
                                   VehicleSpecificationCode = 5,
                               },
                               new VehicleSpecificationDto
                               {
                                   VehicleSpecificationCode = 11,
                               }},
                                 VehicleFuel = "Benzene"
                            },
                             new VehicleDetailDto
                            {
                                  DeductibleValue =100,
                               VehicleAxleWeight= 20000,
                               VehicleBodyTypeCode = "1",
                               VehicleChassisNumber ="1",
                               Attachment=null,
                               VehicleCylinders = 1,
                               VehicleEngineSizeCode=1,
                               VehicleId = 4012,
                               VehicleIdTypeCode=1,
                               VehicleLoad = 1  ,
                               VehicleMajorColorCode=1,
                               VehicleMakerCode=1,
                               VehicleMileage= 1,
                               VehicleMileageExpectedAnnualCode=1,
                               VehicleModelCode=1,
                               VehicleModelYear= 2010,
                               VehicleModification= true ,
                               VehicleOwnerName ="user" ,
                               VehicleOwnerTransfer = true ,
                               VehicleModificationDetails="test details",
                               VehicleRegExpiryDate="11-11-1432",
                               VehicleRegPlaceCode=1,
                               VehicleTransmissionTypeCode=1,
                               VehicleUseCode=1,
                               VehicleValue=130000,
                               VehicleWeight = 1000,
                               VehicleMajorColor="red" ,
                               VehicleMaker ="BMW",
                               //VehicleMakerLogo ="https://www.hdwallpaper.nu/wp-content/uploads/2015/02/url1.jpg",
                               //VehiclePicture ="https://www.hdwallpaper.nu/wp-content/uploads/2015/02/url1.jpg",
                               VehicleModel="HTY",
                               VehicleRegPlace ="Alriad",

                                VehicleSpecifications = new List<VehicleSpecificationDto> {new VehicleSpecificationDto
                               {
                                   VehicleSpecificationCode = 3,
                               },new VehicleSpecificationDto
                               {
                                   VehicleSpecificationCode = 5,
                               },
                               new VehicleSpecificationDto
                               {
                                   VehicleSpecificationCode = 11,
                               }},
                                 VehicleFuel = "Benzene"
                            },
                            new VehicleDetailDto
                            {
                                  DeductibleValue =100,
                               VehicleAxleWeight= 20000,
                               VehicleBodyTypeCode = "1",
                               VehicleChassisNumber ="1",
                               Attachment=null,
                               VehicleCylinders = 1,
                               VehicleEngineSizeCode=1,
                               VehicleId = 4013,
                               VehicleIdTypeCode=1,
                               VehicleLoad = 1  ,
                               VehicleMajorColorCode=1,
                               VehicleMakerCode=1,
                               VehicleMileage= 1,
                               VehicleMileageExpectedAnnualCode=1,
                               VehicleModelCode=1,
                               VehicleModelYear= 2010,
                               VehicleModification= true ,
                               VehicleOwnerName ="user" ,
                               VehicleOwnerTransfer = true ,
                               VehicleModificationDetails="test details",
                               VehicleRegExpiryDate="11-11-1432",
                               VehicleRegPlaceCode=1,
                               VehicleTransmissionTypeCode=1,
                               VehicleUseCode=1,
                               VehicleValue=500000,
                               VehicleWeight = 1000,
                               VehicleMajorColor="red" ,
                               VehicleMaker ="BMW",
                               //VehicleMakerLogo ="https://www.hdwallpaper.nu/wp-content/uploads/2015/02/url1.jpg",
                               //VehiclePicture ="https://www.hdwallpaper.nu/wp-content/uploads/2015/02/url1.jpg",
                               VehicleModel="HTY",
                               VehicleRegPlace ="Alriad",

                                VehicleSpecifications = new List<VehicleSpecificationDto> {new VehicleSpecificationDto
                               {
                                   VehicleSpecificationCode = 3,
                               },new VehicleSpecificationDto
                               {
                                   VehicleSpecificationCode = 5,
                               },
                               new VehicleSpecificationDto
                               {
                                   VehicleSpecificationCode = 11,
                               }},
                                 VehicleFuel = "Benzene"
                            }
                        }
            };
        }

        private SayarahIntegration CreateSayarahIntegrationLog(CarInformationRequestDto request, string ExternalId, string UserId, string Channel)
        {
            var log = new SayarahIntegration();
            log.UserIp = _utilities.GetUserIp();
            log.ServerIp = _utilities.GetServerIp();
            log.UserAgent = _utilities.GetUserAgent();
            log.CreateDate = DateTime.Now;
            log.ReferenceId = request.ReferenceId;
            log.ExternalId = ExternalId;
            log.Request = JsonConvert.SerializeObject(request);
            log.Method = "GetCarInformation";
            log.CreateUser = UserId;
            log.Channel = Channel;
            log.ServiceUrl = _settings.SayarahSettings.GetCarInformationServiceUrl;
            return log;
        }

        public ServiceDto<ReserveTheCarResponseDto> ReserveTheCarDuringTheClientSession(ReserveTheCarRequestDto request, string ExternalId, string UserId, string Channel, CancellationToken token)
        {

            var log = new SayarahIntegration();
            log.UserIp = _utilities.GetUserIp();
            log.ServerIp = _utilities.GetServerIp();
            log.UserAgent = _utilities.GetUserAgent();
            log.CreateDate = DateTime.Now;
            ServiceDto<ReserveTheCarResponseDto> output = new ServiceDto<ReserveTheCarResponseDto>();
            try
            {
                log.ReferenceId = request.ReferenceId;
                log.ExternalId = ExternalId;
                log.Request = JsonConvert.SerializeObject(request);
                log.Method = "ReserveTheCarDuringTheClientSession";
                log.CreateUser = UserId;
                log.Channel = Channel;
                log.ServiceUrl = _settings.SayarahSettings.ReserveTheCarServiceUrl;
                _utilities.InitiateSslTrust();
                Task<HttpResponseMessage> postTask = _httpClient.PostAsync(token , _settings.SayarahSettings.GetCarInformationServiceUrl, request);

                DateTime dtBeforeCalling = DateTime.Now;
                postTask.Wait();
                DateTime dtAfterCalling = DateTime.Now;
                log.ServiceResponseTimeInSeconds = dtAfterCalling.Subtract(dtBeforeCalling).Seconds.ToString();
                HttpResponseMessage response = postTask.Result;
                if (response == null)
                {
                    output.ErrorCode = ServiceDto<ReserveTheCarResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response is null";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    _mediator.Publish(new NqdiLogEvent { Log = log }, token);
                    return output;
                }
                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    output.ErrorCode = ServiceDto<ReserveTheCarResponseDto>.ErrorCodes.ServiceError;
                    output.ErrorDescription = "Service returned bad request.";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    _mediator.Publish(new NqdiLogEvent { Log = log }, token);
                    return output;
                }
                if (response.Content == null)
                {
                    output.ErrorCode = ServiceDto<ReserveTheCarResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response.Content is Null";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    log.Response = JsonConvert.SerializeObject(response);
                    _mediator.Publish(new NqdiLogEvent { Log = log }, token);
                    return output;
                }
                if (string.IsNullOrEmpty(response.Content.ReadAsStringAsync().Result))
                {
                    output.ErrorCode = ServiceDto<ReserveTheCarResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response.Content.ReadAsStringAsync().Result is null";
                    log.ErrorCode = output.ErrorCode.ToString(); ;
                    log.ErrorDescription = output.ErrorDescription;
                    log.Response = JsonConvert.SerializeObject(response);
                    _mediator.Publish(new NqdiLogEvent { Log = log }, token);
                    return output;
                }
                log.Response = response.Content.ReadAsStringAsync().Result;
                var responseModel = JsonConvert.DeserializeObject(log.Response);
                var sarayah_Response = JsonConvert.DeserializeObject<ReserveTheCarResponseDto>(response.Content.ReadAsStringAsync().Result);
                if (sarayah_Response != null && sarayah_Response.Errors != null &&
                    sarayah_Response.Errors.Count > 0)
                {
                    StringBuilder servcieErrors = new StringBuilder();
                    StringBuilder servcieErrorsCodes = new StringBuilder();
                    foreach (var error in sarayah_Response.Errors)
                    {
                        servcieErrors.AppendLine("Error Code: " + error.Code + " and the error message : " + error.Message);
                        servcieErrorsCodes.AppendLine(error.Code);
                    }

                    output.ErrorCode = ServiceDto<ReserveTheCarResponseDto>.ErrorCodes.ServiceError;
                    output.ErrorDescription = "Funding Service response error is : " + servcieErrors.ToString();
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    _mediator.Publish(new NqdiLogEvent { Log = log }, token);
                    return output;
                }
                output.Output = sarayah_Response;
                output.ErrorCode = ServiceDto<ReserveTheCarResponseDto>.ErrorCodes.Success;
                output.ErrorDescription = "Success";
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = output.ErrorDescription;
                _mediator.Publish(new NqdiLogEvent { Log = log }, token);
                return output;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.ToString());

                output.ErrorCode = ServiceDto<ReserveTheCarResponseDto>.ErrorCodes.ServiceException;
                output.ErrorDescription = ex.ToString();
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = ex.ToString();
                _mediator.Publish(new NqdiLogEvent { Log = log }, token);
                return output;
            }
        }
    }
}
