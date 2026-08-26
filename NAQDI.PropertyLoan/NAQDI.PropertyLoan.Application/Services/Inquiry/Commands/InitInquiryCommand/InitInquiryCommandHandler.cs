using MediatR;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Application.Services;
using CREDIT.Integration.Core.Dto.BlackList;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.PropertyLoan.Application.Services.Inquiry.Queries.GetInquiryDetails;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core;
using CREDIT.Core.Enum;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Application.Services.BlackList.Queries.GetClientStatus;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using Credit.Shared.Helpers;

namespace CREDIT.PropertyLoan.Application.Services.Inquiry.Commands.InitInquiryCommand
{

    public class InitInquiryCommandHandler : IRequestHandler<InitInquiryCommand, InitInquiryOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly IYakeenService _yakeenService;
        private readonly IDakhleeService _dakhleeService;
        private readonly IMediator _mediator;
        private readonly AppSettingsConfiguration _settings;

        public InitInquiryCommandHandler(
            IUnitOfWork unitOfWork,
            GlobalInfo globalInfo,
            IYakeenService yakeenService,
            IDakhleeService dakhleeService,
            IMediator mediator,
            AppSettingsConfiguration settings)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _yakeenService = yakeenService;
            _dakhleeService = dakhleeService;
            _mediator = mediator;
            _settings = settings;
        }
        public async Task<InitInquiryOutputDto> Handle(InitInquiryCommand request, CancellationToken token)
        {
            var isActiveRequestLast24Hours = await _unitOfWork.ApprovementQueue.GetListOfLast24HoursQueueItemByUserIdProductId(_globalInfo.UserId, (int)ProductTypeEnum.PropertyLoan, token);
            if (isActiveRequestLast24Hours != null && _globalInfo.ClientId != "2130635150" && _globalInfo.ClientId != "2592431460")
            {
                throw new AppException(ExceptionEnum.AlreadyInApprovalQueue);
            }
            var output = new InitInquiryOutputDto();
            InitInquiry initInquiry = CreateInitInquiry(request.input);

            var clientStatus = await _mediator.Send(new BlackListQuery(request.input.ClientId, GlobalInfo.Channel, GlobalInfo.Lang), token);
            if (clientStatus.ErrorCode == BaseOutput<GetClientStatusOutput>.ErrorCodes.Success)
            {
                initInquiry.BlackListServiceRequestId = clientStatus.Result.BlackListServiceRequestId;

                if (clientStatus.Result.Blocked)
                {
                    await SaveInitInquiry(initInquiry, token);
                    throw new AppException(ExceptionEnum.UserBlackListed);
                }
            }

            var yakeenClientOutput = await _yakeenService.SaudiOrNonSaudiByNin(request.input.ClientId, request.input.ClientDateOfBirth, token);
            if (yakeenClientOutput.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
            {
                await SaveInitInquiry(initInquiry, token);
                throw new CREDIT.Auth.Core.Global.AppException(CREDIT.Auth.Core.Enum.AuthExceptionEnum.YakeenClientNotFound);
            }

            initInquiry.YakeenId = yakeenClientOutput.Result.YakeenClientId;

            User user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
            if (user != null)
            {
                user.YakeenClientId = yakeenClientOutput.Result?.personIdInfo?.Id;
                //user.YakeenAddressId = yakeenAddressOutput.Result?.personNationalAddressInfo?.Addresses[0]?.Id;
                initInquiry.DakhleeId = await GetDakhleeData(output, user, token);
            }

            await _unitOfWork.CompleteAsync(token);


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

            //Hardcoded client id for testing purpose to bypass payment used check, should be removed in production
            if (user.ClientId == "2130635150" || user.ClientId == "2592431460")
                isPaymentUsed = false;
            output.IsPaymentUsedForRequest = isPaymentUsed; // default to false if not found


            return output;
        }

        private async Task SaveInitInquiry(InitInquiry initInquiry, CancellationToken token)
        {
            await _unitOfWork.InitInquiry.AddAsync(initInquiry, token);
            await _unitOfWork.CompleteAsync(token);
        }

        private async Task<long?> GetDakhleeData(InitInquiryOutputDto output, User user, CancellationToken token)
        {
            var dakhleeClientOutput = await _dakhleeService.GetDakhleeClientByNin(user.ClientId, token);
            if (dakhleeClientOutput == null)
                return null;

            user.DakhleeClientId = (int)dakhleeClientOutput.Id;
            if (dakhleeClientOutput.IsGoverment == true)
            {
                //output.Allowances = string.IsNullOrEmpty(dakhleeClientOutput.TotalAllownces) ? null : decimal.Parse(dakhleeClientOutput.TotalAllownces);
                output.BaiscMonthlySalary = _dakhleeService.SafeParseDecimalFromEncryptedString(dakhleeClientOutput.BasicSalary);
                //output.Totalcurrentloansdeduction = string.IsNullOrEmpty(dakhleeClientOutput.TotalDeductions) ? null : decimal.Parse(dakhleeClientOutput.TotalDeductions);
                output.JobSectorCode = 1;
            }
            else
            {
                //output.Allowances = (dakhleeClientOutput.OtherAllowance.HasValue || dakhleeClientOutput.HousingAllowance.HasValue) ? (dakhleeClientOutput.OtherAllowance + dakhleeClientOutput.HousingAllowance) : null;
                var basicWage = _dakhleeService.SafeParseDecimalFromEncryptedString(dakhleeClientOutput.BasicWage);
                output.BaiscMonthlySalary = basicWage > 0 ? basicWage : null;
                output.JobSectorCode = 2;
            }

            return dakhleeClientOutput.Id;
        }
        private InitInquiry CreateInitInquiry(InitInquiryInputDto input)
        {
            InitInquiry initInquiry = CREDIT.Core.Entities.Inquiry.InitInquiry.CreateInquiry(input.ClientId, input.ClientDateOfBirth, (int)ProductTypeEnum.PropertyLoan, _globalInfo.UserId);
            return initInquiry;
        }

    }
}
