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

namespace CREDIT.PersonalLoan.Application.Services.Profile.Queries.GetActiveUserFundingRequest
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
                throw new AppException(Core.Enum.ExceptionEnum.UserNotFound);

            var userFinalApprovalResponses = await _unitOfWork.FinalApprovalResponse.GetFinalApprovalResponsesByUser(user.Id, request.productId, token);
            var activeFundingsData = new List<GetActiveUserFundingRequestOutputDto>();

            if (userFinalApprovalResponses is null)
                return activeFundingsData;

            List<string> referncesList = new List<string>();

            var activeUserLoans = await _unitOfWork.UserLoan.GetUserActiveFunding(user.Id, request.productId, token);

            if (!(activeUserLoans is null))
                activeUserLoans.ToList().ForEach(x => referncesList.Add(x.ReferenceId));

            var activeUserFinalApprovalResponses = userFinalApprovalResponses.Where(item => referncesList.Any(x => item.ReferenceId.Equals(x)));// has a user loan recored.
            var userFundingResponses = await _unitOfWork.FundingResponse.GetAllFundingByUserIdAndReference(user.Id, referncesList, request.productId, token);
            List<long> FundingResponsesIds = new List<long>();
            activeUserFinalApprovalResponses.ToList().ForEach(x => FundingResponsesIds.Add(x.Id));
            var providerattachments = await _unitOfWork.FundingResponseAttachment.GetFundingResponseAttachmentsByFundingResponseId(FundingResponsesIds, token);

            foreach (var item in userFinalApprovalResponses)
            {
                var activeFundItem = new GetActiveUserFundingRequestOutputDto();
                activeFundItem.ProviderAttachments = new List<string>();
                if (providerattachments.Any())
                {
                    foreach (var attachmentitem in providerattachments)
                    {
                        activeFundItem.ProviderAttachments.Add(attachmentitem.AttachmentName);
                    }
                }
                activeFundItem.FundingStartDate = item.LoanStartDate;
                activeFundItem.FundingEndDate = item.LoanEndDate;
                activeFundItem.FundingNo = item.QuotationNo;
                if (!(activeUserLoans is null))
                {
                    activeFundItem.FundingStatusEnum = activeUserLoans.Any(x => x.ReferenceId.Equals(item.ReferenceId)) ?
                                                  FundingStatusEnum.ActiveFunding : FundingStatusEnum.NotActive;
                }
                activeFundItem.ProviderName = item.FinalApprovalRequest.ProviderName;
                activeFundItem.FundingAmount = item.TotalAmountFinancing;
                Agreement agreement = await _unitOfWork.Agreement.GetByRefIdAsync(item.ReferenceId, token);
                if (agreement != null)
                    activeFundItem.AgreementFileUrl = Path.Combine(agreement.FilePath, agreement.FileName);
                activeFundingsData.Add(activeFundItem);
            }
            return activeFundingsData.ToList();
        }
    }
}
