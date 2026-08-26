using MediatR;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.UnitOfWork;
using CREDIT.AutoLeasing.Application.Services.UseCases;
using System;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Application.DTO.Dto.Funding.Output;

namespace CREDIT.AutoLeasing.Application.Services.Funding.Commands.CheckoutFunding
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

            var fundingRequest = await _unitOfWork.FundingRequest.GetFirstOrDefault(request.input.ExternalId, request.input.ClientId, Constants.ProductTypeId, token);
            if (fundingRequest == null)
                throw new AppException(ExceptionEnum.ExternalIdNotExist);

            var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(request.input.ReferenceId, request.input.ExternalId, Constants.ProductTypeId, token);
            if (fundingResponse == null)
                throw new AppException(ExceptionEnum.ExternalIdNotExist);

            output = Mapper.MapperObject.Mapper.Map<CheckoutFundingOutputDto>(fundingResponse);
            output.ProductTypeId = inquiry.ProductTypeId;

            output.FullName = inquiry?.FirstNameEn + " " + inquiry?.MiddleNameEn + " " + inquiry?.LastNameEn;
            output.Logo = fundingResponse.ProviderName;
            if (!String.IsNullOrEmpty(inquiry?.QuotationPdf))
            {
                output.PDFQuotation = inquiry.QuotationPdf;
            }

            if (fundingRequest.SelectedVehicleId != null)
            {
                var vechileDetails = await _unitOfWork.VehicleDetail.GetVehicleDetailByRequestId(fundingRequest.SelectedVehicleId.Value, token);
                if (vechileDetails != null)
                {
                    output.VehicleDetail = Mapper.MapperObject.Mapper.Map<VehicleDetailOutputDto>(vechileDetails);
                    output.VehicleDetail.VehicleModelCode = inquiry.VehicleModelId.Value;
                    output.VehicleDetail.VehicleMakerCode = inquiry.VehicleMakerId.Value;
                    output.VehicleDetail.VehicleModelYear = inquiry.VehicleModelYear.Value;
                    output.VehicleDetail.VehicleModel = GlobalInfo.Lang == "ar" ? vechileDetails.VehicleModel.NameAr : vechileDetails.VehicleModel.NameEn;
                    output.VehicleDetail.VehicleMaker = GlobalInfo.Lang == "ar" ? vechileDetails.VehicleMaker.NameAr : vechileDetails.VehicleMaker.NameEn;
                }
            }
            else
            {
                output.VehicleDetail = new VehicleDetailOutputDto
                {
                    //VehicleMaker = inquiry.VehicleMaker.NameEn,
                    //VehicleModel = inquiry.VehicleModel.NameEn,
                    VehicleModelCode = inquiry.VehicleModelId.Value,
                    VehicleMakerCode = inquiry.VehicleMakerId.Value,
                    VehicleModelYear = inquiry.VehicleModelYear.Value,
                    VehicleValue = inquiry.VehicleValue,
                    StructureNo = inquiry.StructureNo,
                    QuotationPdf = inquiry.QuotationPdf,
                    VehicleModel = GlobalInfo.Lang == "ar" ? inquiry.VehicleModel.NameAr : inquiry.VehicleModel.NameEn,
                    VehicleMaker = GlobalInfo.Lang == "ar" ? inquiry.VehicleMaker.NameAr : inquiry.VehicleMaker.NameEn
                };
            }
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
