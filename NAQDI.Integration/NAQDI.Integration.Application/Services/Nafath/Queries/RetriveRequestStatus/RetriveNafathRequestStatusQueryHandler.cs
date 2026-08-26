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

namespace CREDIT.Integration.Application.Services.Nafath.Queries.RetriveRequestStatus
{
    public class RetriveNafathRequestStatusQueryHandler : IRequestHandler<RetriveNafathRequestStatusQuery, BaseOutput<RetriveRequestStatusResponseModel>>
    {
        private readonly INafathWebClient _nafathWebClient;
        private readonly IMediator _mediator;
        private readonly IUtilities _utilities;
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        public RetriveNafathRequestStatusQueryHandler(
            INafathWebClient nafathWebClient,
            IUnitOfWork unitOfWork,
            IMediator mediator,
            IUtilities utilities,
            GlobalInfo globalInfo)
        {
            _nafathWebClient = nafathWebClient;
            _mediator = mediator;
            _utilities = utilities;
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
        }
        public async Task<BaseOutput<RetriveRequestStatusResponseModel>> Handle(RetriveNafathRequestStatusQuery input, CancellationToken token)
        {
            NafathIntegration log = new NafathIntegration();
            var output = new BaseOutput<RetriveRequestStatusResponseModel>();
            string channel = GlobalInfo.Channel;
            string userId = _globalInfo.UserId;
            try
            {
                log = CreateNafathIntegrationLog(string.Empty, channel, userId, "RetriveRequestStatus");
                var nafathClient = await _unitOfWork.NafathRequest.GetNafathRequest(input.request.TransId, token);
                if (nafathClient == null)
                    throw new AppException(ExceptionEnum.YakeenClientNotFound);

                log.ClientId = nafathClient.NationalId;

                RetriveRequestStatusRequestModel request = new RetriveRequestStatusRequestModel();
                request.nationalId = nafathClient.NationalId;
                request.transId = nafathClient.TransId;
                request.random = nafathClient.Random;

                log.Request = JsonConvert.SerializeObject(input.request);
                DateTime dtBeforeCalling = DateTime.Now;

                string res = await _nafathWebClient.RetriveRequestStatus(request, token);
                Serilog.Log.Information($"Nafath GetPendingStatus response: {res}");

                log.Response = res;
                DateTime dtAfterCalling = DateTime.Now;
                log.ServiceResponseTimeInSeconds = dtAfterCalling.Subtract(dtBeforeCalling).Seconds.ToString();
                if (res == null)
                {
                    SetOutputAndLogError(log, output, "NotFound", BaseOutput<RetriveRequestStatusResponseModel>.ErrorCodes.NotFound);
                    await SaveNafathIntegrationLog(log, token);
                    return output;
                }

                var nafathResult = JsonConvert.DeserializeObject<RetriveRequestStatusResponseModel>(res);
                nafathClient.Status = nafathResult.Status;
                nafathClient.UpdateDate = DateTime.Now;
                nafathClient.UpdateUser = userId;
                await _unitOfWork.CompleteAsync(token);

                await SaveNafathIntegrationLog(log, token);

                output.Result = new RetriveRequestStatusResponseModel() { Status = nafathResult.Status, UserId = userId, ClientId = nafathClient.NationalId };
                output.ErrorCode = BaseOutput<RetriveRequestStatusResponseModel>.ErrorCodes.Success;
                output.ErrorDescription = "Success";
                return output;

            }
            catch (Exception ex)
            {
                SetOutputAndLogError(log, output, ex.ToString(),
                    BaseOutput<RetriveRequestStatusResponseModel>.ErrorCodes.ServerException);
                await SaveNafathIntegrationLog(log, token);
                Serilog.Log.Error(ex, ex.ToString());

                return output;
            }
        }
        private static void SetOutputAndLogError(NafathIntegration log, BaseOutput<RetriveRequestStatusResponseModel> output,
         string errorDescription, BaseOutput<RetriveRequestStatusResponseModel>.ErrorCodes errorCode)
        {
            Serilog.Log.Error($"Nafath GetPendingStatus error: {output.ErrorDescription}");

            output.ErrorCode = errorCode;
            output.ErrorDescription = "NotFound";
            log.ErrorCode = output.ErrorCode.ToString();
            log.ErrorDescription = output.ErrorDescription;
        }
        private async Task SaveNafathIntegrationLog(NafathIntegration log, CancellationToken token)
        {
            await _mediator.Publish(new IntegrationLogEvent(log), new CancellationToken());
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
