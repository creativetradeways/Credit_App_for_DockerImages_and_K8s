

using Credit.Integration.Application.Providers.Services.Interfaces;
using CREDIT.Core.Entities.CREDIT.Lookups.Credit;
using CREDIT.Integeration.Application.Providers.Services.Interfaces;
using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.HyperPay.InPut;
using CREDIT.Integration.Core.Dto.Integeration.HyperPay.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.RiyadBank.InPut;
using CREDIT.Integration.Core.Dto.Integeration.RiyadBank.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.HyperPay;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core.Inegration;
using CREDIT.Integration.Core.Inegration.ProvidersIntegration.RiyadBank;
using CREDIT.Integration.Core.UnitOfWork;
using MailKit.Search;
using MediatR;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Globalization;
using System.Linq.Expressions;
using System.Text.Json;

namespace CREDIT.Integeration.Application.Providers.Services.RiyadBank
{
    public class RiyadBankTokenService : IRiyadBankTokenService
    {
        private readonly AppSettingsConfiguration _setting;
        private readonly IRiyadBankTokenWebClient _riyadBankTokenWebClient;
        public readonly IMediator _mediator;
        private readonly IUtilities _utilities;
        private readonly GlobalInfo _globalInfo;
        private readonly IUnitOfWork _unitOfWork;
        public RiyadBankTokenService(AppSettingsConfiguration setting,
                               IRiyadBankTokenWebClient riyadBankTokenWebClient,
                               IUtilities utilities,
                               GlobalInfo globalInfo,
                               IMediator mediator,
                               IUnitOfWork unitOfWork)
        {
            _setting = setting;
            _riyadBankTokenWebClient = riyadBankTokenWebClient;
            _utilities = utilities;
            _globalInfo = globalInfo;
            _mediator = mediator;
            _unitOfWork = unitOfWork;
        }

        public async Task<RiyadBankTokenOutPut> GetTokenAsync(CancellationToken token)
        {
            try
            {


                // var output = new BaseOutput<RiyadBankTokenOutPut>();

                var output = await _riyadBankTokenWebClient.GetTokenAsync(token);

                // if (output.Result != null)
                //  {
                //      output.ErrorCode = BaseOutput<HyperPayCheckoutResponse>.ErrorCodes.Success;
                //   }


                //  else
                //  {
                //      Serilog.Log.Information("HyperPay Service Issue: Getting Null Response ");
                //       output.ErrorCode = BaseOutput<HyperPayCheckoutResponse>.ErrorCodes.Failed;
                //   }

                return output;

            }
            catch (Exception ex)
            {
                // Serilog.Log.Information("HyperPay Service Issue: " + ex.Message);
                throw;
            }
        }
      



    }
}


