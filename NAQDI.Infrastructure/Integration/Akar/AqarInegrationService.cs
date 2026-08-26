
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using CREDIT.Core.Dto.Integraion;
using CREDIT.Core.Enum;
using CREDIT.Core.Helpers;
using CREDIT.Core.UnitOfWork;
using CREDIT.Core;
using CREDIT.Core.Dto.Integraion.Akar;
using CREDIT.Core.Entities.Logs.Logging;
using CREDIT.Core.Inegration.Akar;
using CREDIT.Core.Entities.Property;
using System.Threading;
using CREDIT.Infrastructure.Service.Log;
using MediatR;

namespace CREDIT.Infrastructure.Integration.Akar
{
    public class AqarInegrationService : IAqarInegrationService
    {
        private readonly IHttpClient _httpClient;
        private readonly IUtilities _utilities;
        private readonly AppSettingsConfiguration _settings;
        public readonly IMediator _mediator;
        public AqarInegrationService(IHttpClient httpClient, IUtilities utilities, 
           AppSettingsConfiguration settings, IMediator mediator)
        {
            _httpClient = httpClient;
            _utilities = utilities;
            _settings = settings;
            this._mediator = mediator;
        }


        public ServiceDto<AqarInfoResponseDTO> GetAqarInformationService(AqarRequestDTO request, AqarProvider provider, string ExternalId, string UserId, string Channel, CancellationToken token)
        {
            AqarIntegration log = CreateAqarIntegrationLog(request, provider, ExternalId, UserId, Channel);
            ServiceDto<AqarInfoResponseDTO> output = new ServiceDto<AqarInfoResponseDTO>();
            try
            {
                _utilities.InitiateSslTrust();
                if (_settings.AqarSettings.IsFakeData)
                {
                    CreateAqarInfoWithFakeData(request, output);
                    output.ErrorCode = ServiceDto<AqarInfoResponseDTO>.ErrorCodes.Success;
                    return output;
                }

                Task<HttpResponseMessage> postTask = _httpClient.PostAsync(token , provider.ServiceUrl, request);
                DateTime dtBeforeCalling = DateTime.Now;
                postTask.Wait();
                DateTime dtAfterCalling = DateTime.Now;
                log.ServiceResponseTimeInSeconds = dtAfterCalling.Subtract(dtBeforeCalling).Seconds.ToString();
                HttpResponseMessage response = postTask.Result;
                if (response == null)
                {
                    SetLogAndOutputError(log, output, "response is null",
                        ServiceDto<AqarInfoResponseDTO>.ErrorCodes.NullResponse);
                    // _unitOfWorkLog.AqarIntegrationLog.AddAsync(log, token);
                    _mediator.Publish(new NqdiLogEvent
                    {
                        Log = log
                    }, token);
                    return output;
                }
                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    SetLogAndOutputError(log, output, "Service returned bad request.",
                        ServiceDto<AqarInfoResponseDTO>.ErrorCodes.ServiceError);
                    //_unitOfWorkLog.AqarIntegrationLog.AddAsync(log, token);
                    _mediator.Publish(new NqdiLogEvent
                    {
                        Log = log
                    }, token);
                    return output;
                }
                if (response.Content == null)
                {
                    log.Response = JsonConvert.SerializeObject(response);
                    SetLogAndOutputError(log, output, "response.Content is Null",
                        ServiceDto<AqarInfoResponseDTO>.ErrorCodes.NullResponse);
                    // _unitOfWorkLog.AqarIntegrationLog.AddAsync(log, token);
                    _mediator.Publish(new NqdiLogEvent
                    {
                        Log = log
                    }, token);
                    return output;
                }
                if (string.IsNullOrEmpty(response.Content.ReadAsStringAsync().Result))
                {
                    log.Response = JsonConvert.SerializeObject(response);
                    SetLogAndOutputError(log, output, "response.Content.ReadAsStringAsync().Result is null",
                        ServiceDto<AqarInfoResponseDTO>.ErrorCodes.NullResponse);
                    // _unitOfWorkLog.AqarIntegrationLog.AddAsync(log, token);
                    _mediator.Publish(new NqdiLogEvent
                    {
                        Log = log
                    }, token);
                    return output;
                }

                log.Response = response.Content.ReadAsStringAsync().Result;
                var responseModel = JsonConvert.DeserializeObject(log.Response);

                var aqarInfoResponse = JsonConvert.DeserializeObject<AqarInfoResponseDTO>(response.Content.ReadAsStringAsync().Result);
                if (aqarInfoResponse != null && aqarInfoResponse.Errors != null &&
                    aqarInfoResponse.Errors.Count > 0)
                {
                    StringBuilder servcieErrors = new StringBuilder();
                    StringBuilder servcieErrorsCodes = new StringBuilder();
                    foreach (var error in aqarInfoResponse.Errors)
                    {
                        servcieErrors.AppendLine("Error Code: " + error.Code + " and the error message : " + error.Message);
                        servcieErrorsCodes.AppendLine(error.Code);
                    }

                    SetLogAndOutputError(log, output, "Funding Service response error is : " + servcieErrors.ToString(),
                        ServiceDto<AqarInfoResponseDTO>.ErrorCodes.ServiceError);
                    //_unitOfWorkLog.AqarIntegrationLog.AddAsync(log, token);
                    _mediator.Publish(new NqdiLogEvent
                    {
                        Log = log
                    }, token);
                    return output;
                }
                output.Output = aqarInfoResponse;

                SetLogAndOutputError(log, output, "Success",
                        ServiceDto<AqarInfoResponseDTO>.ErrorCodes.Success);
                //_unitOfWorkLog.AqarIntegrationLog.AddAsync(log, token);
                _mediator.Publish(new NqdiLogEvent
                {
                    Log = log
                }, token);
                return output;
            }
            catch (Exception ex)
            {
                SetLogAndOutputError(log, output, ex.ToString(),
                        ServiceDto<AqarInfoResponseDTO>.ErrorCodes.ServiceException);
                //_unitOfWorkLog.AqarIntegrationLog.AddAsync(log, token);
                _mediator.Publish(new NqdiLogEvent
                {
                    Log = log
                }, token);
                Serilog.Log.Error(ex, ex.ToString());

                return output;
            }
        }

        private static void SetLogAndOutputError(AqarIntegration log, ServiceDto<AqarInfoResponseDTO> output,
            string errorDescription, ServiceDto<AqarInfoResponseDTO>.ErrorCodes errorCode)
        {
            output.ErrorCode = ServiceDto<AqarInfoResponseDTO>.ErrorCodes.NullResponse;
            output.ErrorDescription = "response is null";
            log.ErrorCode = output.ErrorCode.ToString();
            log.ErrorDescription = output.ErrorDescription;
        }

        private void CreateAqarInfoWithFakeData(AqarRequestDTO request, ServiceDto<AqarInfoResponseDTO> output)
        {
            output.Output = new AqarInfoResponseDTO
            {
                QuotationDate = DateTime.Now,
                QuotationExpiryDate = DateTime.Now.AddYears(1),
                QuotationNo = DateTime.Now.Ticks.ToString(),
                ReferenceId = request.ReferenceId,
                StatusCode = StatusCodeEnum.Success,
                AqarDetails = new List<AqarDetailDto>
                        {
                            new AqarDetailDto
                            {
                               PropertyCode = 1,
                               FeaturesAndAmenities = new List<Core.Dto.Integraion.Funding.FeaturesAndAmenitiesDto>
                               {
                                   new Core.Dto.Integraion.Funding.FeaturesAndAmenitiesDto
                                   {
                                       AdditionalStairCasee= true,
                                       Annex = true,
                                       DriverRoom = true ,
                                       IndoorParking  = true ,
                                       MaidsRoom= true ,
                                       RoofTop = true ,
                                       TwoSeparateEntrances= true ,
                                       WalkInCloset = true ,
                                       Yard = true
                                   }
                               },
                               AdditionalInformation  = new List<Core.Dto.Integraion.Funding.AdditionalInformationDto>
                               {
                                   new Core.Dto.Integraion.Funding.AdditionalInformationDto
                                   {
                                       Age = "1",
                                       Apartments = 2,
                                       Electricity = true,
                                       Facade ="test",
                                       Furniture = false  ,
                                       NumberofParkings = 3,
                                       PropertyLength= 1000,
                                       PropertyType = "شقة",
                                       PropertyWidth= 1000,
                                       TotalFloors= 3,
                                       Water = false
                                   }
                               },
                               ContentsOFProperty = new List<Core.Dto.Integraion.Funding.ContentsOfPropertyDto>
                               {
                                   new Core.Dto.Integraion.Funding.ContentsOfPropertyDto
                                   {
                                       BathRooms= 3,
                                       BedRooms= 3,
                                       BuiltUpArea=2,
                                       LandArea=2,
                                       LivingRooms = 1
                                   }
                               },
                               FixturesandFittings = new List<Core.Dto.Integraion.Funding.FixturesAndFittingsDto>
                               {
                                   new Core.Dto.Integraion.Funding.FixturesAndFittingsDto
                                   {
                                       ElectricalGarageDoor = false,
                                       GypsumBoardDecoration=false,
                                       PorcelainFlooring = true
                                   }
                               },
                               LocationandNearby = new List<Core.Dto.Integraion.Funding.LocationAndNearbyDto>
                               {
                                   new Core.Dto.Integraion.Funding.LocationAndNearbyDto
                                   {
                                       PropertyAddress ="street 7, No 1 ,Al Riyad KSA " ,
                                       PropertyCity = "الرياض",
                                       PropertyCityCode ="1",
                                       PropertyCoordinates =" 40°N, 74°W"
                                   }
                               },
                               PropertyFile = "https://images.pexels.com/photos/106399/pexels-photo-106399.jpeg?auto=compress&cs=tinysrgb&w=1260&h=750&dpr=1" ,
                               PropertyPicture ="https://images.pexels.com/photos/106399/pexels-photo-106399.jpeg?auto=compress&cs=tinysrgb&w=1260&h=750&dpr=1"
                            }
                        }
            };
        }

        private AqarIntegration CreateAqarIntegrationLog(AqarRequestDTO request, AqarProvider provider, string ExternalId, string UserId, string Channel)
        {
            var log = new AqarIntegration();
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
            log.ServiceUrl = provider.ServiceUrl;
            return log;
        }
    }
}

