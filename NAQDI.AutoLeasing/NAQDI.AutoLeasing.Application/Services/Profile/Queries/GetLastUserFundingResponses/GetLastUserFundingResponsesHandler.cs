using MediatR;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.AutoLeasing.Application.Services.Profile.Queries.GetActiveUserFundingRequest;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Profile.Output;

namespace CREDIT.AutoLeasing.Application.Services.Profile.Queries.GetLastUserFundingResponses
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
            List<GetProfileFundingOutPutDto> output = new List<GetProfileFundingOutPutDto>();
            var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
            if (user == null)
                throw new AppException(ExceptionEnum.UserNotFound);

            var lastinquiry = await _unitOfWork.InquiryRequest.GetLastInquiryWithRelatedDataForClient(user.ClientId, request.productId, token);
            if (lastinquiry == null)
                throw new AppException(ExceptionEnum.InquiryNotFound);

            var LastclientQuotations = await _unitOfWork.FundingResponse.GetUserLastFundingByExternalId(lastinquiry.ExternalId, request.productId
                , token);
            if (LastclientQuotations == null)
                throw new AppException(ExceptionEnum.CanNotGetFunding);

            Mapper.MapperObject.Mapper.Map(LastclientQuotations, output, typeof(FundingResponse), typeof(GetProfileFundingOutPutDto));
            if ((LastclientQuotations.Count > 0))
            {
                foreach (var item in LastclientQuotations)
                {
                    var vehicleId = item.FundingRequest.SelectedVehicleId.Value;
                    var vehicleDetail = await _unitOfWork.VehicleDetail.GetVehicleDetailByRequestId(vehicleId, token);
                    foreach (var detail in output)
                    {
                        if (detail.ReferenceId == item.ReferenceId)
                        {
                            detail.VehicleDetail = new VehicleDetailOutputDto
                            {
                                VehicleModelCode = vehicleDetail.VehicleModel.Code,
                                VehicleMakerCode = vehicleDetail.VehicleMaker.Code,
                                VehicleModelYear = vehicleDetail.VehicleModelYear,
                                VehicleValue = vehicleDetail.VehicleValue,
                                StructureNo = vehicleDetail.VehicleChassisNumber
                            };

                            detail.InquiryOutPut = new ProfileQuotationInquiryOutPut()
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
                                ClientId = lastinquiry.ClientId,
                                TypeOfDwellingCode = lastinquiry.TypeOfDwellingCode
                            };
                        }
                    }
                }
            }
            return output;
        }
    }
}
