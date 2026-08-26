using MediatR;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.CreditCard.Application.Services.Profile.Queries.GetActiveUserFundingRequest;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Profile.Output;

namespace CREDIT.CreditCard.Application.Services.Profile.Queries.GetUserStatistics
{ 
    public class GetUserStatisticsHandler : IRequestHandler<GetUserStatisticsQuery, GetUserStatisticsOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly CREDIT.Auth.Core.UnitOfWork.IUnitOfWork  _unitOfWorkAuth;

        private readonly GlobalInfo _globalInfo;
        public GetUserStatisticsHandler( IUnitOfWork unitOfWork, GlobalInfo globalInfo , CREDIT.Auth.Core.UnitOfWork.IUnitOfWork unitOfWorkAuth)
        {
            this._unitOfWork = unitOfWork;
            this._globalInfo = globalInfo;
            this._unitOfWorkAuth = unitOfWorkAuth;
        }
        public async Task<GetUserStatisticsOutputDto> Handle(GetUserStatisticsQuery request, CancellationToken token)
        {
            var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
            if (user == null)            
                throw new AppException(Core.Enum.ExceptionEnum.UserNotFound);

            var UserFundingResponses = await _unitOfWork.FundingResponse.GetAllFundingByUserIdAsync(user.Id, request.productId, token);
            var UserSelectedFundingResponses = await _unitOfWork.ApprovementQueue.GetListOfQueueItemByUserId(user.Id, token);
            var UserTickets = await _unitOfWorkAuth.UserTickets.GetAllUserTickets(user.Id, token);
            var UserActiveLonas = await _unitOfWork.UserCreditCard.GetUserActiveFunding(user.Id, token);

            return new GetUserStatisticsOutputDto
            {
                UserActiveLoanCount = UserActiveLonas?.Count ?? 0,//signed by nafath.
                EndedPersonalLoanCount = "Soon",
                NewProductLoansCount = "Soon",
                UserSelectedQuotationsCount = UserSelectedFundingResponses?.Count() ?? 0,
                UserLatestQuotationsCount = UserFundingResponses?.Count() ?? 0,
                UserTicketsCount = UserTickets?.Count() ?? 0,
            };
        }
    }
}
