using MediatR;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.PropertyLoan.Application.Services.UseCases;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Profile.Output;

namespace CREDIT.PropertyLoan.Application.Services.Funding.Queries
{
    public class GetActiveFundingRequestsCommandHandler : IRequestHandler<GetActiveFundingRequestsCommand, List<GetActiveFundingRequestsOutputDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        
        private readonly GlobalInfo _globalInfo;

        public GetActiveFundingRequestsCommandHandler(
            IUnitOfWork unitOfWork,
            GlobalInfo globalInfo)
        {
            _unitOfWork = unitOfWork;
            
            _globalInfo = globalInfo;
        }
        public async Task<List<GetActiveFundingRequestsOutputDto>> Handle(GetActiveFundingRequestsCommand request, CancellationToken token)
        {
            var output = new List<GetActiveFundingRequestsOutputDto>();
            var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
            if (user is null)
                throw new AppException(ExceptionEnum.UserNotFound);

            List<FundingResponse> activeFundingRequests = await _unitOfWork.FundingResponse.GetAllFundingByUserIdAsync(_globalInfo.UserId, request.ProductTypeId, token);
            return CREDIT.PropertyLoan.Application.Mapper.MapperObject.Mapper.Map<List<GetActiveFundingRequestsOutputDto>>(activeFundingRequests);


        }

    }
}
