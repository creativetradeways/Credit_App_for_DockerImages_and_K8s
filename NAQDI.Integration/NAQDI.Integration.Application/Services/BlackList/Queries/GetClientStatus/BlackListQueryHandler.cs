using MediatR;
using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Dto.BlackList;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Providers;
using CREDIT.Integration.Core.Entities.Integeration.BlackList;
using CREDIT.Integration.Core.Enum;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core.UnitOfWork;
using CREDIT.Integration.Infrastructure.Service;
using Newtonsoft.Json;
using System;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Integration.Core.Inegration;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Application.Services.Yakeen;
using CREDIT.Integration.Core.Entities.Logging;

namespace CREDIT.Integration.Application.Services.BlackList.Queries.GetClientStatus
{
    public class BlackListQueryHandler : IRequestHandler<BlackListQuery, BaseOutput<GetClientStatusOutput>>
    { 
        private readonly IBlackListWebClient _blacklistWebClient;
        private readonly IYakeenService _YakeenService;
        private readonly IMediator _mediator;
        private readonly IUtilities _utilities;
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _setiings;
        private readonly IMailSender _mailSender;
        private readonly IMailCreator _mailCreator;

        public BlackListQueryHandler(
            IBlackListWebClient blacklistWebClient,
            IUnitOfWork unitOfWork,
            IMediator mediator,
            IUtilities utilities,
            GlobalInfo globalInfo,
            AppSettingsConfiguration setiings,
            IYakeenService YakeenService
,
            IMailSender mailSender,
            IMailCreator mailCreator)
        {
            _blacklistWebClient = blacklistWebClient;
            _mediator = mediator;
            _utilities = utilities;
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _setiings = setiings;
            _YakeenService = YakeenService;
            _mailSender = mailSender;
            _mailCreator = mailCreator;
        }

        public async Task<BaseOutput<GetClientStatusOutput>> Handle(BlackListQuery request, CancellationToken token)
        {
            var output = new BaseOutput<GetClientStatusOutput>();

            BlackListIntegration log = CreateLogEntity(token, request.clientId, request.channel);
            try
            {
                var client = await _YakeenService.GetYakeenClient(request.clientId, token);
                if (client == null)                
                    throw new AppException(ExceptionEnum.YakeenClientNotFound);
                
                BlackListRequestModel model = CreateRequestModel(token, request.clientId, client);

                DateTime dtBeforeCalling = DateTime.Now;
                string url = _setiings.BlackListSettings.URL1;
                log.Request = string.Format(url, model.ClientFullNameEn);//, model.BirthDate);

                var stringresponse = await _blacklistWebClient.SendRequest(model, token);

                log.Response = stringresponse;
                SetServiceResponseTimeInSeconds(token, log, dtBeforeCalling);

                if (stringresponse == null)
                {
                    SetOutputError(output);
                    SetLogError(output, log);
                    await SaveLog(token, log);
                    return output;
                }

                BlackListResponseModel result = JsonConvert.DeserializeObject<BlackListResponseModel>(stringresponse);
                if (result == null)
                {
                    SetOutputError(output);
                    SetLogError(output, log);
                    await SaveLog(token, log);
                    return output;
                }

                BlackListServiceRequest item = CreateBlackListServiceRequest(token, request.clientId, model, result);

                if (item.IsTheUserOnBlacklist)
                    await SendEmailToOperationTeam(token, request.lang, model);

                await SaveBlackListServiceRequest(token, item);

                await SaveLog(token, log);
                SetOutputSuccess(output, item, item.Id);
                return output;
            }
            catch (Exception ex)
            {
                SetOutputException(output, ex);

                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = output.ErrorDescription;
                Serilog.Log.Error(ex, ex.ToString());

                await SaveLog(token, log);

                return output;
            }
        }

        #region private

        private void SetServiceResponseTimeInSeconds(CancellationToken token, BlackListIntegration log, DateTime dtBeforeCalling)
        {
            DateTime dtAfterCalling = DateTime.Now;
            log.ServiceResponseTimeInSeconds = dtAfterCalling.Subtract(dtBeforeCalling).Seconds.ToString();
        }

        private void SetOutputException(BaseOutput<GetClientStatusOutput> output, Exception ex)
        {
            output.ErrorCode = BaseOutput<GetClientStatusOutput>.ErrorCodes.ServerException;
            output.ErrorDescription = ex.ToString();
        }
        private void SetOutputSuccess(BaseOutput<GetClientStatusOutput> output, BlackListServiceRequest item,
            long? BlackListServiceRequestId = null)
        {
            output.Result = new GetClientStatusOutput
            {
                Blocked = item.IsTheUserOnBlacklist,
                BlackListServiceRequestId = BlackListServiceRequestId
            };
            output.ErrorCode = BaseOutput<GetClientStatusOutput>.ErrorCodes.Success;
            output.ErrorDescription = "Success";
        }
        private void SetLogError(BaseOutput<GetClientStatusOutput> output, BlackListIntegration log)
        {
            log.ErrorCode = output.ErrorCode.ToString();
            log.ErrorDescription = output.ErrorDescription;
        }
        private void SetOutputError(BaseOutput<GetClientStatusOutput> output)
        {
            output.ErrorCode = BaseOutput<GetClientStatusOutput>.ErrorCodes.Failed;
            output.ErrorDescription = "Null Response";
        }

        private BlackListServiceRequest CreateBlackListServiceRequest(CancellationToken token, string ClientId, BlackListRequestModel model, BlackListResponseModel result)
        {
            var item = new BlackListServiceRequest();
            item.ClientID = ClientId;
            item.CreateDate = DateTime.Now;
            item.IsTheUserOnBlacklist = result.Count > 0;

            //if (model.ClientID == "1001035755")
            //    item.IsTheUserOnBlacklist = true;
            if (result?.Results != null &&
      result.Results.Count > 0 &&
      result.Results[0].Confidence_score < 0.9m)
                item.IsTheUserOnBlacklist = true;
            return item;
        }
        private BlackListIntegration CreateLogEntity(CancellationToken token, string ClientId, string channel)
        {
            return new BlackListIntegration
            {
                ServerIP = _utilities.GetServerIP(),
                Channel = channel ?? string.Empty,
                ClientId = ClientId,
                CreateDate = DateTime.Now,
                Method = "GetBlackListStatus",
                UserAgent = _utilities.GetUserAgent(),
                UserIP = _utilities.GetUserIP()
            };
        }
        private BlackListRequestModel CreateRequestModel(CancellationToken token, string ClientId, YakeenClientDTO client)
        {
            BlackListRequestModel model = new BlackListRequestModel();
            model.ClientFullNameAr = client.FirstNameAr + " " + client.MiddelNameAr + " " + client.LastNameAr;
            model.ClientFullNameEn = client.FirstNameT + " " + client.FatherNameT + " " + client.GrandFatherNameT + " " + client.FamilyNameT;
            model.ClientIDTypeCode = client.ClientIDTypeCode;
            model.ClientID = ClientId;
            model.ReferenceID = _utilities.GetNewReferenceId();
            model.BirthDate = client.DateOfBirth.Replace("-", "/");
            return model;
        }
        private async Task SendEmailToOperationTeam(CancellationToken token, string lang, BlackListRequestModel model)
        {
            string subject = await _mailCreator.CreateMailSubject(token, EN_MailMethodsEnum.BlackList);
            string mailBody = await _mailCreator.CreateMailBody(token, lang, "", model.ClientID, "", EN_MailMethodsEnum.BlackList, 1);
            mailBody = mailBody.Replace("#NAME#", model.ClientFullNameEn);
            mailBody = mailBody.Replace("#ID#", model?.ClientID);
            await _mailSender.SendMailAsync(_setiings.MailSettings.OperationTeamMail, mailBody, subject, token);
        }

        private async Task SaveLog(CancellationToken token, BlackListIntegration log)
        {
            var logEvent = new IntegrationLogEvent();
            logEvent.Log = log;
            _mediator.Publish(logEvent, new CancellationToken());

        }
        private async Task SaveBlackListServiceRequest(CancellationToken token, BlackListServiceRequest item)
        {
            await _unitOfWork.BlackListServiceRequest.AddAsync(item, token);
            await _unitOfWork.CompleteAsync(token);
        } 
        #endregion


    }
}
