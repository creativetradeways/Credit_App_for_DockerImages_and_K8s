using MediatR;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Dto.Integraion.Wathq;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Property;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Application.Services;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Simah.InPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using CREDIT.Integration.Core.Entities.Integeration.Simah;
using CREDIT.PropertyLoan.Application.Services.UseCases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Application.DTO.Dto.Funding.Output;

namespace CREDIT.PropertyLoan.Application.Services.Funding.Commands.CheckoutFunding
{
    public class CheckoutFundingCommandHandler : IRequestHandler<CheckoutFundingCommand, CheckoutFundingOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IYakeenService _yakeenService;
        private readonly GlobalInfo _globalInfo;

        public CheckoutFundingCommandHandler(
            IUnitOfWork unitOfWork,
            IYakeenService yakeenService,
            GlobalInfo globalInfo)
        {
            _unitOfWork = unitOfWork;
            _yakeenService = yakeenService;
            _globalInfo = globalInfo;
        }
        public async Task<CheckoutFundingOutputDto> Handle(CheckoutFundingCommand request, CancellationToken token)
        {
            var output = new CheckoutFundingOutputDto();
            if (!request.input.Disclaimer)
                throw new AppException(ExceptionEnum.DisclaimerError);

            User user = await _unitOfWork.User.GetFirstOrDefault(request.input.ClientId, token);
            if (user is null)
                throw new AppException(ExceptionEnum.UserNotFound);

            var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(request.input.ExternalId, Constants.ProductTypeId, token);
            if (inquiry == null)
                throw new AppException(ExceptionEnum.ExternalIdNotExist);

            var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(request.input.ReferenceId, Constants.ProductTypeId, token);
            if (fundingResponse == null)
                throw new AppException(ExceptionEnum.ExternalIdNotExist);

            var fundingRequest = _unitOfWork.FundingRequest.Find(x => x.Id == fundingResponse.FundingRequestId, token).FirstOrDefault();
            if (fundingRequest == null)
                throw new AppException(ExceptionEnum.ExternalIdNotExist);



            var yakeenReqModl = YakeenInfoRequestModel.Create(
                         BirthDate: inquiry.ClientDateOfBirth,
                         ClientId: inquiry.ClientId,
                         Channel: GlobalInfo.Channel,
                         UserId: _globalInfo.UserId,
                         UserName: _globalInfo.UserName
                     );

            var yakeenUser = await _yakeenService.SaudiOrNonSaudiByNin(inquiry.ClientId, inquiry.ClientDateOfBirth, token);
            if (yakeenUser == null)
                throw new AppException(ExceptionEnum.UserNotFound);

            output = Mapper.MapperObject.Mapper.Map<CheckoutFundingOutputDto>(fundingResponse);

            var userIban = await _unitOfWork.UserIban.GetUserIban(request.input.ExternalId, fundingResponse.ProviderId, token);
            if (userIban != null)
            {
                output.Iban = userIban.Iban;
            }

            if (fundingRequest.AqarDetailId.HasValue)
            {

                var aqarDetails = _unitOfWork.AqarDetail.Find(x => x.Id == fundingRequest.AqarDetailId, token, null,
                     "ContentsOFProperty,AdditionalInformation,FeaturesAndAmenities,FixturesandFittings,LocationandNearby"
                    ).FirstOrDefault();

                output.AqarDetails = Mapper.MapperObject.Mapper.Map<AqarDetailsOutputDto>(aqarDetails);
            }
            else
            {
                var WatheqDetails = _unitOfWork.WatheqDetail.Find(x => x.SaqNo == inquiry.SAQNo, token, null,
                     "DeedDetails,CourtDetails,DeedInfo,OwnerDetails,DeedLimitsDetails,RealEstateDetails"
                    ).FirstOrDefault();
                output.WatheqDetails = Mapper.MapperObject.Mapper.Map<WatheqResponseDto>(WatheqDetails);

            }
            output.FullName = yakeenUser.Result.personBasicInfo.firstNameT + " " + yakeenUser.Result.personBasicInfo.fatherNameT + " " + yakeenUser.Result.personBasicInfo.grandFatherNameT;
            output.Key = fundingResponse.ProviderName;


            bool isPaymentUsed;

            var hasUnusedPayments = (await _unitOfWork.FundingResponse
                .GetListPaymentUnUsed(_globalInfo.UserId, token)).Count > 0;

            if (hasUnusedPayments)
            {
                isPaymentUsed = false;
            }
            else
            {
                var hasRejectedOffers = (await _unitOfWork.FundingResponse
                    .GetListOfOfferRejected(_globalInfo.UserId, token)).Count > 0;

                isPaymentUsed = hasRejectedOffers
                    ? false
                    : await _unitOfWork.ApprovementQueue.GetIsPaymentUsedByUserIdAsync(_globalInfo.UserId, token);
            }
            // Assign to output (handle null safely)
            output.IsPaymentUsedForRequest = isPaymentUsed; // default to false if not found

            return output;
        }

       

    }
}
