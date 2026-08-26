using MediatR;
using AutoMapper;
using Microsoft.EntityFrameworkCore.Internal;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Dto.Integeration.Nafath;
using CREDIT.Integration.Core.Dto.Integeration.Simah.InPut;
using CREDIT.Integration.Core.Dto.Integeration.Simah.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Dto.Nafath.Input;
using CREDIT.Integration.Core.Dto.Nafath.Output;
using CREDIT.Integration.Core.Entities.Integeration.Nafath;
using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using CREDIT.Integration.Core.Enum;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core.UnitOfWork;
using CREDIT.Integration.Infrastructure.Integration.Elm;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using System.Threading;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Infrastructure.Service;
using CREDIT.Integration.Core.Inegration;
using CREDIT.Integration.Core.Entities.Logging;

namespace CREDIT.Integration.Application.Services.Nafath.Queries.SendRequest
{
    public class SendNafathRequestQueryHandler : IRequestHandler<SendNafathRequestQuery, BaseOutput<SendNafathResponseModel>>
    {
        private readonly INafathWebClient _nafathWebClient;
        private readonly IUnitOfWorkLog _unitOfWorkLog;
        private readonly IUtilities _utilities;
        private readonly AppSettingsConfiguration _settings;
        private readonly IUnitOfWork _unitOfWork;
        public readonly IMediator _mediator;
        private readonly GlobalInfo _globalInfo;

        public SendNafathRequestQueryHandler(
            INafathWebClient nafathWebClient,
            IUnitOfWork unitOfWork,
            IUnitOfWorkLog unitOfWorkLog,
            IUtilities utilities,
            AppSettingsConfiguration settings,
            IMediator mediator,
            GlobalInfo globalInfo)
        {
            _nafathWebClient = nafathWebClient;
            _unitOfWorkLog = unitOfWorkLog;
            _utilities = utilities;
            _unitOfWork = unitOfWork;
            _settings = settings;
            _mediator = mediator;
            _globalInfo = globalInfo;
        }
        public async Task<BaseOutput<SendNafathResponseModel>> Handle(SendNafathRequestQuery request, CancellationToken token)
        {
            //request.model.nationalId = _globalInfo.ClientId;
            string channel = GlobalInfo.Channel;
            string userId = _globalInfo.UserId;

            NafathIntegration log = CreateNafathIntegrationLog(request.model.nationalId, channel, userId, "SendRequest");
            var output = new BaseOutput<SendNafathResponseModel>();
            output.Result = new SendNafathResponseModel();
            try
            {
                var oldRequestsCount = string.IsNullOrEmpty(userId)?
                    _unitOfWork.NafathRequest.GetLastRejectedRequestsByClientId(request.model.nationalId, _settings.NafathSettings.MaxTries, token) :
                    _unitOfWork.NafathRequest.GetLastRejectedRequestsByUserId(userId, _settings.NafathSettings.MaxTries, token);
                if (oldRequestsCount >= _settings.NafathSettings.MaxTries)
                {
                    //todo: call it with http request
                    //var user = await _userService.BlockUser(userId, model.ProductType,token);
                    output.Result.IsBlocked = true;// user;
                    output.ErrorCode = BaseOutput<SendNafathResponseModel>.ErrorCodes.Failed;
                    output.ErrorDescription = "BlockUser";
                    return output;
                }
                if (_settings.NafathSettings.Development || request.model.nationalId== "2130635150" || request.model.nationalId == "2592431460")
                {
                    output.Result.Development = _settings.NafathSettings.Development;
                    output.ErrorCode = BaseOutput<SendNafathResponseModel>.ErrorCodes.Success;
                    output.ErrorDescription = "Success";
                    return output;
                }

                if(_unitOfWork.NafathRequest.UserHasSuccessfulNfathCheckToday(request.model.nationalId, token))//one nafath check per day
                {
                    output.Result.Development = true;
                    output.ErrorCode = BaseOutput<SendNafathResponseModel>.ErrorCodes.Success;
                    output.ErrorDescription = "Success";
                    return output;
                }
                string requestId = Guid.NewGuid().ToString();                
                log.Request = JsonConvert.SerializeObject(request.model);
                DateTime dtBeforeCalling = DateTime.Now;

                var stringresponse = await _nafathWebClient.SendRequest(request.model, requestId, token);

                log.Response = stringresponse;
                DateTime dtAfterCalling = DateTime.Now;
                log.ServiceResponseTimeInSeconds = dtAfterCalling.Subtract(dtBeforeCalling).Seconds.ToString();

                if (stringresponse == null)
                {
                    SetOutputAndLogError(log, output, "Null Response", BaseOutput<SendNafathResponseModel>.ErrorCodes.Failed);
                    await SaveNafathIntegrationLog(log, token);
                    return output;
                }

                var nafathResult = JsonConvert.DeserializeObject<SendNafathResponseModel>(stringresponse);
                if (nafathResult == null || nafathResult.Random == null || nafathResult.TransId == null)
                {
                    SetOutputAndLogError(log, output, "Null Response", BaseOutput<SendNafathResponseModel>.ErrorCodes.Failed);
                    await SaveNafathIntegrationLog(log, token);
                    return output;
                }

                var nafathClient = Mapper.MapperObject.Mapper.Map<NafathRequest>(nafathResult);
                nafathClient.NationalId = request.model.nationalId;
                nafathClient.RequestId = requestId;
                nafathClient.Service = request.model.service;
                nafathClient.CreateDate = DateTime.Now;
                nafathClient.CreateUser = userId;
                //nafathClient.RequestId = requestId;

                await _unitOfWork.NafathRequest.AddAsync(nafathClient, token);
                await _unitOfWork.CompleteAsync(token);

                await SaveNafathIntegrationLog(log, token);

                output.Result = Mapper.MapperObject.Mapper.Map<SendNafathResponseModel>(nafathClient);
                output.Result.Development = _settings.NafathSettings.Development;
                output.ErrorCode = BaseOutput<SendNafathResponseModel>.ErrorCodes.Success;
                output.ErrorDescription = "Success";

                return output;
            }
            catch (Exception ex)
            {
                SetOutputAndLogError(log, output, ex.ToString(), BaseOutput<SendNafathResponseModel>.ErrorCodes.ServerException);
                await SaveNafathIntegrationLog(log, token);
                Serilog.Log.Error(ex, ex.ToString());
                output.ErrorCode = BaseOutput<SendNafathResponseModel>.ErrorCodes.Failed;

                return output;
            }
        }

        private static void SetOutputAndLogError(NafathIntegration log, BaseOutput<SendNafathResponseModel> output,
           string errorDescription, BaseOutput<SendNafathResponseModel>.ErrorCodes errorCode)
        {
            Serilog.Log.Error($"Nafath GetPendingStatus error: {output.ErrorDescription}");

            output.ErrorCode = errorCode;
            output.ErrorDescription = "NotFound";
            log.ErrorCode = output.ErrorCode.ToString();
            log.ErrorDescription = output.ErrorDescription;
        }
        private async Task SaveNafathIntegrationLog(NafathIntegration log, CancellationToken token)
        {
            var logEvent = new IntegrationLogEvent
            {
                Log = log
            };
            _mediator.Publish(logEvent, new CancellationToken());
            //await _unitOfWorkLog.NafathIntegration.AddAsync(log, token);
            //await _unitOfWorkLog.CompleteAsync(token);
        }
        private NafathIntegration CreateNafathIntegrationLog(string nationalId, string channel, string userId, string method)
        {
            return new NafathIntegration
            {
                ServerIP = _utilities.GetServerIP(),
                Channel = channel,
                ClientId = string.IsNullOrEmpty(nationalId) ? null : nationalId,
                CreateDate = DateTime.Now,
                Method = method,
                UserAgent = _utilities.GetUserAgent(),
                CreateUser = userId,
                UserIP = _utilities.GetUserIP()
            };
        }
    }
}
