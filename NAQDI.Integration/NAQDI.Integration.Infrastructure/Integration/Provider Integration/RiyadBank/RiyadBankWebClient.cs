using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Dto.Integeration.RiyadBank.InPut;
using CREDIT.Integration.Core.Dto.Integeration.RiyadBank.OutPut;
using CREDIT.Integration.Core.Entities.Logging;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core.Inegration.ProvidersIntegration.RiyadBank;
using CREDIT.Integration.Core.UnitOfWork;
using CREDIT.Integration.Infrastructure.Service;
using MediatR;
using System.Text.Json;
namespace CREDIT.Integration.Infrastructure.Integration.Provider_Integration.RiyadBank
{
    public class RiyadBankWebClient : IRiyadBankWebClient
    {
        public readonly IMediator _mediator;
        private readonly IUnitOfWork unitOfWork;
        private readonly AppSettingsConfiguration settings;
        private readonly IUtilities _utilities;
        private readonly IRiyadBankHttp _riyadBankHttp;
        private readonly GlobalInfo _globalInfo;

        public RiyadBankWebClient(IMediator mediator,
            AppSettingsConfiguration settings,
            IUnitOfWork unitOfWork,
            IUtilities utilities,
            IRiyadBankHttp riyadBankHttp,
            GlobalInfo globalInfo)
        {
            this._mediator = mediator;
            this.settings = settings;
            this.unitOfWork = unitOfWork;
            _utilities = utilities;
            _riyadBankHttp = riyadBankHttp;
            _globalInfo = globalInfo;
        }
        private RiyadBankIntegration CreateRiyadBankLog(string MethodName)
        {
            var log = new RiyadBankIntegration
            {
                ServerIP = _utilities.GetServerIP(),
                CreateDate = DateTime.Now,
                Method = MethodName,
                UserAgent = _utilities.GetUserAgent(),
                CreateUser = _globalInfo.UserId,
                UserIP = _utilities.GetUserIP()
            };
            return log;
        }
        public async Task<RiyadBankGenerateInitialOfferOutPut> GenerateInitialOffer(RiyadBankGenerateInitialOfferInPut generateInitialOfferRequest, CancellationToken token)
        {
            RiyadBankIntegration log = CreateRiyadBankLog("GenerateInitialOffer");

            log.Request = JsonSerializer.Serialize(generateInitialOfferRequest);

            var response = await _riyadBankHttp.GenerateInitialRBOfferAsync(generateInitialOfferRequest, settings.RiyadBankSettings.RequestClientId, settings.RiyadBankSettings.AcceptLanguage);

            var formattedResponse = JsonSerializer.Serialize(response.Content, new JsonSerializerOptions { WriteIndented = true });
            log.Response = formattedResponse;
            await _mediator.Publish(new IntegrationLogEvent(log), token);

            if (response.IsSuccessStatusCode)

            {
                return response.Content;
            }

            else
            {
                // Serilog.Log.Information("Riyad Bank GenerateInitialOffer Issue " + response.Error.Content);

                throw new AppException(Core.Enum.ExceptionEnum.HyperPayCheckOutIDNotFound, $"Riyad Bank GenerateInitialOffer API error: {response.StatusCode} ");
            }
        }
    
        public async Task<RiyadBankAcceptRejectOfferOutPut> AcceptRejectOffer(string offerID, RiyadBankAcceptRejectOfferInPut acceptRejectOfferRequest, CancellationToken token)
        {
            RiyadBankIntegration log = CreateRiyadBankLog("AcceptRejectOffer");

            log.Request = JsonSerializer.Serialize(new
            {
                acceptRejectOfferRequest,
                offerid = offerID
            });

            var response = await _riyadBankHttp.AcceptRejectRBOfferAsync(offerID, acceptRejectOfferRequest, settings.RiyadBankSettings.RequestClientId, settings.RiyadBankSettings.AcceptLanguage);

            var formattedResponse = JsonSerializer.Serialize(response.Content, new JsonSerializerOptions { WriteIndented = true });

            log.Response = formattedResponse;
            await _mediator.Publish(new IntegrationLogEvent(log), token);

            if (response.IsSuccessStatusCode)

            {
                return response.Content;
            }

            else
            {
                // Serilog.Log.Information("Riyad Bank AcceptRejectOffer Issue " + response.Error.Content);

                throw new AppException(Core.Enum.ExceptionEnum.HyperPayCheckOutIDNotFound, $"Riyad Bank AcceptRejectOffer API error: {response.StatusCode} ");
            }
        }
        public async Task<RiyadBankAcceptRejectFinalOfferOutPut> AcceptRejectFinalOffer(string offerID, RiyadBankAcceptRejectFinalOfferInPut acceptRejectFinalOfferRequest, CancellationToken token)
        {
            RiyadBankIntegration log = CreateRiyadBankLog("AcceptRejectFinalOffer");

            log.Request = JsonSerializer.Serialize(new
            {
                acceptRejectFinalOfferRequest,
                offerid = offerID
            });

            var response = await _riyadBankHttp.AcceptRejectRBFinalOfferAsync(offerID, acceptRejectFinalOfferRequest, settings.RiyadBankSettings.RequestClientId, settings.RiyadBankSettings.AcceptLanguage);
            var formattedResponse = JsonSerializer.Serialize(response.Content, new JsonSerializerOptions { WriteIndented = true });

            log.Response = formattedResponse;
            await _mediator.Publish(new IntegrationLogEvent(log), token);

            if (response.IsSuccessStatusCode)

            {
                return response.Content;
            }

            else
            {
                // Serilog.Log.Information("Riyad Bank AcceptRejectRBFinalOfferAsync Issue " + response.Error.Content);

                throw new AppException(Core.Enum.ExceptionEnum.HyperPayCheckOutIDNotFound, $"Riyad Bank AcceptRejectRBFinalOfferAsync API error: {response.StatusCode} ");
            }
        }

        public async Task<RiyadBankValidateIBANOutPut> ValidateRBIBAN(RiyadBankValidateIBANInPut validateIBANRequest, CancellationToken token)
        {
            RiyadBankIntegration log = CreateRiyadBankLog("ValidateRiyadBankIBAN");

            log.Request = JsonSerializer.Serialize(validateIBANRequest);

            var response = await _riyadBankHttp.ValidateRBIBANAsync(validateIBANRequest,settings.RiyadBankSettings.AcceptLanguage);

            var formattedResponse = JsonSerializer.Serialize(response.Content, new JsonSerializerOptions { WriteIndented = true });
            log.Response = formattedResponse;
            await _mediator.Publish(new IntegrationLogEvent(log), token);

            if (response.IsSuccessStatusCode)

            {
                return response.Content;
            }

            else
            {
                throw new AppException(Core.Enum.ExceptionEnum.HyperPayCheckOutIDNotFound, $"Riyad Bank ValidateIBAN API error: {response.StatusCode} ");
            }
        }
    }
}

