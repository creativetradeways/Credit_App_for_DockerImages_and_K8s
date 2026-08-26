using MediatR;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.PersonalLoan.Application.Services.Profile.Queries.GetActiveUserFundingRequest;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Profile.Output;

namespace CREDIT.PersonalLoan.Application.Services.Profile.Queries.GetLastUserFundingResponses
{ 
    public class GetLastUserFundingResponsesHandler : IRequestHandler<GetLastUserFundingResponsesQuery, List<GetProfileFundingOutPutDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        public GetLastUserFundingResponsesHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo)
        {
            this._unitOfWork = unitOfWork;
            this._globalInfo = globalInfo;
        }
        public async Task<List<GetProfileFundingOutPutDto>> Handle(GetLastUserFundingResponsesQuery request, CancellationToken token)
        {
            var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
            if (user == null)
                throw new AppException(Core.Enum.ExceptionEnum.UserNotFound);

            var lastinquiry = await _unitOfWork.InquiryRequest.GetLastInquiryForClient(user.ClientId, request.productId, token);
            if (lastinquiry == null)
                throw new AppException(Core.Enum.ExceptionEnum.InquiryNotFound);

            var LastclientQuotations = await _unitOfWork.FundingResponse.GetUserLastFundingByExternalId(lastinquiry.ExternalId, request.productId, token);
            if (LastclientQuotations == null)
                throw new AppException(Core.Enum.ExceptionEnum.CanNotGetFunding);

            var quotations = new List<GetProfileFundingOutPutDto>();

            Mapper.MapperObject.Mapper.Map(LastclientQuotations, quotations, typeof(List<FundingResponse>), typeof(List<GetProfileFundingOutPutDto>));
             
            foreach (var item in quotations)
            {
                item.InquiryOutPut = new ProfileQuotationInquiryOutPut()
                {
                    //Allowances = lastinquiry.Allowances,
                    ExternalId = lastinquiry.ExternalId,
                    BaiscMonthlySalary = lastinquiry.BasicMonthlySalary,
                    ClientDateOfBirth = lastinquiry.ClientDateOfBirth,
                    ClientIdExpiryDate = lastinquiry.ClientIdExpiryDate,
                    ClientIdIssuePlace = lastinquiry.ClientIdIssuePlace,
                    EducationCode = lastinquiry.EducationId,
                    OtherExpenses = lastinquiry.PersonalFinance,
                    TypeOfSalary = lastinquiry.TypeOfSalary,
                    JobSectorCode = lastinquiry.JobSectorCode,
                    LoanAmount = lastinquiry.LoanAmount,
                    ClientId = lastinquiry.ClientId,
                    TypeOfDwellingCode = lastinquiry.TypeOfDwellingCode
                };
            }
            return quotations;
        }
    }
}
