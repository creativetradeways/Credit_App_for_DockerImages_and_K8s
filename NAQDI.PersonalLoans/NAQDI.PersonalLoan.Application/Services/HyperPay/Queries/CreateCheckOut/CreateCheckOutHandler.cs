using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.HyperPay.OutPut;
using CREDIT.Integration.Core.Inegration;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.PersonalLoan.Application.Services.HyperPay.Queries.CreateCheckOut
{
    public class CreateCheckOutHandler : IRequestHandler<CreateCheckOutQuery, HyperPayCheckoutOutputDTO>
    {
        private readonly CREDIT.Integration.Core.UnitOfWork.IUnitOfWork _unitOfWorkIntg;
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly IHyperPayWebClient _hyperPayWebClient;
        private readonly IHyperPayService _hyperpayService;
        public CreateCheckOutHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo,
            CREDIT.Integration.Core.UnitOfWork.IUnitOfWork unitOfWorkIntg, IHyperPayWebClient hyperPayWebClient, IHyperPayService hyperpayService)
        {
            this._unitOfWork = unitOfWork;
            this._globalInfo = globalInfo;
            this._unitOfWorkIntg = unitOfWorkIntg;
            this._hyperPayWebClient = hyperPayWebClient;
            this._hyperpayService = hyperpayService;
        }
        public async Task<HyperPayCheckoutOutputDTO> Handle(CreateCheckOutQuery request, CancellationToken token)
        {
            var output = new HyperPayCheckoutOutputDTO();


            var data = await _hyperpayService.CreateCheckout(request.input, token);
            if (data.Result != null || data.ErrorCode == BaseOutput<HyperPayCheckoutResponse>.ErrorCodes.Success)
            {
                output.CheckoutId = data.Result.Id;
                output.MerchantTransactionId = data.Result.MerchantTransactionId;
            }

            return output;
        }
    }


}

