using MediatR;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Core;
using CREDIT.Core.Dto.Integraion.SMS;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.Notifications;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Core.Dto.BlackList;
using CREDIT.Integration.Core.Dto.IDto;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Integration.Application.Services.BlackList.Queries.GetClientStatus;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.Funding.Output;

namespace CREDIT.CreditCard.Application.Services.Funding.Commands
{
    public class SendOtpCommandHandler : IRequestHandler<SendOtpCommand, SendOTPOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IYakeenService _yakeenService;
        private readonly GlobalInfo _globalInfo;
        private readonly IUtilities _utilities;
        private readonly IMediator _mediator;
        private readonly AppSettingsConfiguration _settings;
        private readonly CREDIT.Auth.Core.UnitOfWork.IUnitOfWork _unitOfWorkAuth;
        private readonly ISmsNotification _smsProvider;

        public SendOtpCommandHandler(
            IUnitOfWork unitOfWork,
            IYakeenService yakeenService,
            GlobalInfo globalInfo,
            IUtilities utilities,
            IMediator mediator,
            AppSettingsConfiguration settings,
            Auth.Core.UnitOfWork.IUnitOfWork unitOfWorkAuth,
            ISmsNotification smsProvider)
        {
            _unitOfWork = unitOfWork;
            _yakeenService = yakeenService;
            _globalInfo = globalInfo;
            _utilities = utilities;
            _mediator = mediator;
            _unitOfWorkAuth = unitOfWorkAuth;
            _smsProvider = smsProvider;
            _settings= settings;
        }
        public async Task<SendOTPOutputDto> Handle(SendOtpCommand request, CancellationToken token)
        {
            var output = new SendOTPOutputDto();
            var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
            if (user == null)
                throw new AppException(ExceptionEnum.RecordNotExist);

            var clientStatus = await _mediator.Send(new BlackListQuery(user.ClientId, GlobalInfo.Channel, GlobalInfo.Lang), token);
            if (clientStatus.ErrorCode == BaseOutput<GetClientStatusOutput>.ErrorCodes.Success)
            {
                if (clientStatus.Result.Blocked)
                {
                    throw new AppException(ExceptionEnum.UserBlackListed);
                }
            }

            var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(request.input.ReferenceId, request.ProductTypeId, token);
            if (fundingResponse == null)
            {
                throw new AppException(ExceptionEnum.ItemNotFound);
            }

            string otp = _utilities.GetOtpRandom().ToString();
            if (!await SendOtpSms(otp, user.ClientId, user.Email, user.PhoneNumber,
                _globalInfo.LangIsArabic() ? fundingResponse.Provider.NameAr : fundingResponse.Provider.NameEn,
                request.input.ReferenceId, Integration.Core.Enum.SMSMethodEnum.SubmitFunding, token))
                throw new AppException(ExceptionEnum.SendSmsFailed);

            output.Success = true;
            output.Otp = otp;
            return output;
        }
        private async Task<bool> SendOtpSms(string otp, string clientId, string email, string phoneNumber, string provider, string referenceId, Integration.Core.Enum.SMSMethodEnum method, CancellationToken token)
        {
            UserOTP newOtp = UserOTP.CreateCreditUserOTP(method.ToString(), clientId, phoneNumber, email, otp,
                _settings.Settings.OtpExpiryDateMinutes == 0 ? 5 : _settings.Settings.OtpExpiryDateMinutes,
                referenceId);
            var smsModel = SmsRequestDto.Create(
                           Email: email,
                           ProductType: ProductTypeEnum.CreditCard.GetHashCode(),
                           QuotationNo: "",
                           SystemUrl: "",
                           PhoneNumber: phoneNumber,
                           //MessageBody: otp,
                           SmsTemplate: "SMSSubmitLoanRequest",
                           Otp: otp,
                           Provider: provider,
                           Method: method.ToString(),
                           Module: ProductTypeEnum.CreditCard.ToString(),
                           Channel: "",
                           ReferenceId: clientId,
                           LinkToBeShortened: "",
                           Status: "",
                           BankName: provider);
            var smsOutput = await _smsProvider.SendSmsAsync(smsModel, token);
            if (smsOutput.IsSuccessStatusCode)
            {
                await _unitOfWorkAuth.UserOTP.AddAsync(newOtp, token);
                await _unitOfWorkAuth.CompleteAsync(token);
                return true;
            }
            return false;
        }
    }
}
