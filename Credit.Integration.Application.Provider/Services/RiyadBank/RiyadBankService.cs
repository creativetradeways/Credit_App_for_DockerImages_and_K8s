using CREDIT.Core.Entities.CREDIT.Lookups.Credit;
using CREDIT.Integeration.Application.Providers.Services.Interfaces;
using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.RiyadBank.InPut;
using CREDIT.Integration.Core.Dto.Integeration.RiyadBank.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core.Inegration;
using CREDIT.Integration.Core.Inegration.ProvidersIntegration.RiyadBank;
using CREDIT.Integration.Core.UnitOfWork;
using MediatR;

namespace CREDIT.Integeration.Application.Providers.Services.RiyadBank
{
    public class RiyadBankService : IRiyadBankService
    {
        private readonly AppSettingsConfiguration _setting;
        private readonly IRiyadBankWebClient _riyadBankWebClient;
        public readonly IMediator _mediator;
        private readonly IUtilities _utilities;
        private readonly GlobalInfo _globalInfo;
        private readonly IUnitOfWork _unitOfWork;
        public RiyadBankService(AppSettingsConfiguration setting,
                               IRiyadBankWebClient riyadBankWebClient,
                               IUtilities utilities,
                               GlobalInfo globalInfo,
                               IMediator mediator,
                               IUnitOfWork unitOfWork)
        {
            _setting = setting;
            _riyadBankWebClient = riyadBankWebClient;
            _utilities = utilities;
            _globalInfo = globalInfo;
            _mediator = mediator;
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseOutput<RiyadBankGenerateInitialOfferOutPut>> GenerateInitialRBOffer(RiyadBankGenerateInitialOfferInPut generatInitialOfferRequestInput, CancellationToken token)
        {
            try
            {
                var output = new BaseOutput<RiyadBankGenerateInitialOfferOutPut>();

                output.Result = await _riyadBankWebClient.GenerateInitialOffer(generatInitialOfferRequestInput, token);

                if (output.Result != null)
                {
                    output.ErrorCode = BaseOutput<RiyadBankGenerateInitialOfferOutPut>.ErrorCodes.Success;
                }


                else
                {
                    Serilog.Log.Information("RiyadBank GenerateInitialRBOffer Service Issue: Getting Null Response ");
                    output.ErrorCode = BaseOutput<RiyadBankGenerateInitialOfferOutPut>.ErrorCodes.Failed;
                }

                return output;

            }
            catch (Exception ex)
            {
                Serilog.Log.Information("RiyadBank GenerateInitialRBOffer Service Issue: " + ex.Message);
                throw;
            }
        }
        public async Task<BaseOutput<RiyadBankAcceptRejectOfferOutPut>> AcceptRejectRBOffer(string OfferID, RiyadBankAcceptRejectOfferInPut acceptRejectOfferRequestInput, CancellationToken token)
        {
            try
            {

                var output = new BaseOutput<RiyadBankAcceptRejectOfferOutPut>();

                output.Result = await _riyadBankWebClient.AcceptRejectOffer(OfferID, acceptRejectOfferRequestInput, token);

                if (output.Result != null)
                {
                    output.ErrorCode = BaseOutput<RiyadBankAcceptRejectOfferOutPut>.ErrorCodes.Success;
                }


                else
                {
                    Serilog.Log.Information("RiyadBank AcceptRejectRBOffer Service Issue: Getting Null Response ");
                    output.ErrorCode = BaseOutput<RiyadBankAcceptRejectOfferOutPut>.ErrorCodes.Failed;
                }

                return output;

            }
            catch (Exception ex)
            {
                Serilog.Log.Information("RiyadBank AcceptRejectRBOffer Service Issue: " + ex.Message);
                throw;
            }
        }
        public async Task<BaseOutput<RiyadBankAcceptRejectFinalOfferOutPut>> AcceptRejectFinalOffer(string offerID, RiyadBankAcceptRejectFinalOfferInPut acceptRejectFinalOfferRequest, CancellationToken token)
        {
            try
            {
                var output = new BaseOutput<RiyadBankAcceptRejectFinalOfferOutPut>();

                output.Result = await _riyadBankWebClient.AcceptRejectFinalOffer(offerID, acceptRejectFinalOfferRequest, token);

                if (output.Result != null)
                {
                    output.ErrorCode = BaseOutput<RiyadBankAcceptRejectFinalOfferOutPut>.ErrorCodes.Success;
                }


                else
                {
                    Serilog.Log.Information("Riyad Bank AcceptRejectFinalOffer Service Issue: Getting Null Response ");
                    output.ErrorCode = BaseOutput<RiyadBankAcceptRejectFinalOfferOutPut>.ErrorCodes.Failed;
                }

                return output;

            }
            catch (Exception ex)
            {
                 Serilog.Log.Information("Riyad Bank AcceptRejectFinalOffer Service Issue: " + ex.Message);
                throw;
            }
        }
        public async Task<BaseOutput<RiyadBankValidateIBANOutPut>>ValidateRBIBAN(RiyadBankValidateIBANInPut validateRBIBANRequest, CancellationToken token)
        {
            try
            {
                var output = new BaseOutput<RiyadBankValidateIBANOutPut>();

                output.Result = await _riyadBankWebClient.ValidateRBIBAN(validateRBIBANRequest, token);

                if (output.Result != null)
                {
                    output.ErrorCode = BaseOutput<RiyadBankValidateIBANOutPut>.ErrorCodes.Success;
                }


                else
                {
                    Serilog.Log.Information("Riyad Bank ValidateIBAN Service Issue: Getting Null Response ");
                    output.ErrorCode = BaseOutput<RiyadBankValidateIBANOutPut>.ErrorCodes.Failed;
                }

                return output;

            }
            catch (Exception ex)
            {
                 Serilog.Log.Information("Riyad Bank ValidateIBAN Service Issue: " + ex.Message);
                throw;
            }
        }



    }
}


