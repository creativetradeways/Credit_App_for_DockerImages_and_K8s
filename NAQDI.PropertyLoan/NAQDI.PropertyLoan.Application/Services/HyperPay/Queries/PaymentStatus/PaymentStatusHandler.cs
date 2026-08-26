
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.HyperPay.OutPut;
using CREDIT.Integration.Core.Inegration;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.PropertyLoan.Application.Services.HyperPay.Queries.PaymentStatus 
{ 
     public class PaymentStatusHandler : IRequestHandler<PaymentStatusQuery, HyperPayPaymentStatusOutputDTO>
    {
        private readonly CREDIT.Integration.Core.UnitOfWork.IUnitOfWork _unitOfWorkIntg;
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
      
        private readonly IHyperPayService _hyperpayService;
        public PaymentStatusHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo,
            CREDIT.Integration.Core.UnitOfWork.IUnitOfWork unitOfWorkIntg, IHyperPayWebClient hyperPayWebClient, IHyperPayService hyperpayService)
        {
            this._unitOfWork = unitOfWork;
            this._globalInfo = globalInfo;
            this._unitOfWorkIntg = unitOfWorkIntg;
            this._hyperpayService = hyperpayService;
        }
        public async Task<HyperPayPaymentStatusOutputDTO> Handle(PaymentStatusQuery request, CancellationToken token)
        {
            var output = new HyperPayPaymentStatusOutputDTO();


            var data = await _hyperpayService.GetHyperPayPaymentStatus(request.hyperPayPaymentStatusRequestInput, token);
            if (data.Result != null || data.ErrorCode == BaseOutput<HyperPayPaymentStatusOutputDTO>.ErrorCodes.Success)
            {
                output.Code= data.Result.Code;
                output.Description = data.Result.Description;
            }

            return output;
        }

    }
}
