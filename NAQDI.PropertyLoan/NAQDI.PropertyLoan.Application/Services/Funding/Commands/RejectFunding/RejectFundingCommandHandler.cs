using MediatR;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.UnitOfWork;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Integration.Application.Services.Interfaces;

namespace CREDIT.PropertyLoan.Application.Services.Funding.Commands.RejectFunding
{
    public class RejectFundingCommandHandler : IRequestHandler<RejectFundingCommand, RejectFundingOutput>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IYakeenService _yakeenService;
        private readonly GlobalInfo _globalInfo;
        private readonly IUtilities _utilities;
        private readonly IMediator _mediator;
        public RejectFundingCommandHandler(
            IUnitOfWork unitOfWork,
            IYakeenService yakeenService,
            GlobalInfo globalInfo,
            IUtilities utilities,
            IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _yakeenService = yakeenService;
            _globalInfo = globalInfo;
            _utilities = utilities;
            _mediator = mediator;
        }
        public async Task<RejectFundingOutput> Handle(RejectFundingCommand request, CancellationToken token)
        {
            var referenceId = request.input.ReferenceId;

            // Check if request exists
            if (await _unitOfWork.FundingResponse.GetFunding(request.input.ReferenceId, (int)ProductTypeEnum.PersonalLoan, token)==null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            // Update the record
            var updatedRows = await _unitOfWork.FundingResponse.UpdateFundingResponseStatus(
                referenceId,
                false,
                request.input.RejectReason,
                token);

            return new RejectFundingOutput
            {
                Success = updatedRows > 0
            };
        }
    }
}
