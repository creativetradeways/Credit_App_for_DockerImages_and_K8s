using MediatR;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Profile.Output;

namespace CREDIT.AutoLeasing.Application.Services.Profile.Queries.GetActiveUserFundingRequest
{


    public class GetActiveUserFundingRequestHandler : IRequestHandler<GetActiveUserFundingRequestQuery, IList<GetActiveUserFundingRequestOutputDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        public GetActiveUserFundingRequestHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo)
        {
            this._unitOfWork = unitOfWork;
            this._globalInfo = globalInfo;
        }
        public async Task<IList<GetActiveUserFundingRequestOutputDto>> Handle(GetActiveUserFundingRequestQuery request, CancellationToken token)
        {
            var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
            if (user == null)
                throw new AppException(ExceptionEnum.UserNotFound);

            var userLoans = await _unitOfWork.UserVehcile.GetActiveUserVehcile(user.Id, request.productId, token);
            var activeFundingsData = new List<GetActiveUserFundingRequestOutputDto>();
            if (userLoans is null)
                return activeFundingsData;

            List<string> referncesList = new List<string>();
            userLoans.ToList().ForEach(x => referncesList.Add(x.ReferenceId));

            var activeFinalUserResponse = await _unitOfWork.FinalApprovalResponse.GetFinalApprovalReqAndResByUserId(user.Id, referncesList, request.productId, token);

            if (activeFinalUserResponse == null)
                throw new AppException(ExceptionEnum.RecordNotExist);
 
            activeFundingsData = userLoans.ToList().Select(x => new GetActiveUserFundingRequestOutputDto
            {
                FundingNo = x.QuotationNo,
                FundingStatusEnum = FundingStatusEnum.ActiveFunding,
                ProviderName = x.ProviderName,
                ReferenceId = x.ReferenceId,
            }).ToList();

            foreach (var item in activeFundingsData)
            {
                Agreement agreement = await _unitOfWork.Agreement.GetByRefIdAsync(item.ReferenceId, token);
                if (agreement != null)
                    item.AgreementFileUrl = Path.Combine(agreement.FilePath, agreement.FileName);

            }
            //}
            return activeFundingsData.ToList();
        }
    }
}
