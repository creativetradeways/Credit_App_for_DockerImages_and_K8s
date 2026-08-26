using MediatR;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen;
using CREDIT.CreditCard.Application.Services.UseCases;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.Funding.Output;

namespace CREDIT.CreditCard.Application.Services.Funding.Commands.CheckoutFunding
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

            var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(request.input.ReferenceId, request.input.ExternalId, Constants.ProductTypeId, token);
            if (fundingResponse == null)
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

            output = CREDIT.CreditCard.Application.Mapper.MapperObject.Mapper.Map<CheckoutFundingOutputDto>(fundingResponse);
            output.CreditCardsProductTypeId = inquiry.CreditCardsProductTypeId;

            output.FullName = yakeenUser.Result.personBasicInfo.firstNameT + " " + yakeenUser.Result.personBasicInfo.fatherNameT + " " + yakeenUser.Result.personBasicInfo.grandFatherNameT;
            output.Logo = fundingResponse.ProviderName;

            var fees = await _unitOfWork.FeesType.GetAllAsync(token);
            output.CreditCardFees = output.CreditCardFees.Select(f =>
            {
                f.FeesNameAr = fees.FirstOrDefault(x => x.Id == f.FeesTypeId).NameAr;
                f.FeesNameEn = fees.FirstOrDefault(x => x.Id == f.FeesTypeId).NameEn;
                return f;
            }).ToList();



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
