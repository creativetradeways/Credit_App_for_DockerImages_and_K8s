using MediatR;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.UnitOfWork;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.Funding.Output;

namespace CREDIT.AutoLeasing.Application.Services.Funding.Commands
{
    public class UpdateInitialFundingRequestCommandHandler : IRequestHandler<UpdateInitialFundingRequestCommand, UpdateInitialFundingOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IYakeenService _yakeenService;
        private readonly GlobalInfo _globalInfo;
        private readonly IUtilities _utilities;


        public UpdateInitialFundingRequestCommandHandler(
            IUnitOfWork unitOfWork,
            IYakeenService yakeenService,
            GlobalInfo globalInfo,
            IUtilities utilities)
        {
            _unitOfWork = unitOfWork;
            _yakeenService = yakeenService;
            _globalInfo = globalInfo;
            _utilities = utilities;
        }
        public async Task<UpdateInitialFundingOutputDto> Handle(UpdateInitialFundingRequestCommand request, CancellationToken token)
        {
            var output = new UpdateInitialFundingOutputDto();
            var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(request.input.ExternalId, request.ProductTypeId, token);
            if (inquiry == null)
            {
                throw new AppException(ExceptionEnum.ExternalIdNotExist);
            }

            var initialFundingRequest = await _unitOfWork.InitialFundingRequest.GetFirstOrDefault(request.input.ExternalId, request.ProductTypeId, token);
            if (initialFundingRequest != null)
            {
                initialFundingRequest.BaiscMonthlySalary = request.input.BasicMonthlySalary;
                initialFundingRequest.FinancePeriod = request.input.FinancePeriod;
            }

            inquiry.BasicMonthlySalary = request.input.BasicMonthlySalary;
            inquiry.FinancePeriod = request.input.FinancePeriod;
            await _unitOfWork.CompleteAsync(token);

            output.Status = true;
            return output;

        }   
    }
}
