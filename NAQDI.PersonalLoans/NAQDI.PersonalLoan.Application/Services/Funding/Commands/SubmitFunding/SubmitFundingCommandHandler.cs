using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Auth.Application.Services;
using CREDIT.Auth.Application.Services.Ticket.Queries.SentToUser;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Auth.Infrastructure.Identity;
using CREDIT.Auth.Infrastructure.Migrations;
using CREDIT.Auth.Infrastructure.Notification;
using CREDIT.Core;
using CREDIT.Core.Dto.Integraion.Email;
using CREDIT.Core.Dto.Integraion.SMS;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.Notifications;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Enum;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;

namespace CREDIT.PersonalLoan.Application.Services.Funding.Commands.GetFunding
{
    public class SubmitFundingCommandHandler : IRequestHandler<SubmitFundingCommand, SubmitFundingOutput>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly Core.Notifications.ISmsNotification _smsProvider;
        private readonly Core.Notifications.IEmailNotification _emailSender;
        private readonly IMailCreator _mailCreator;
        private readonly IMediator _mediator;
        private readonly AppSettingsConfiguration _settings;
        private readonly GlobalInfo _globalInfo;
        private readonly IAuthOtpService _oTpService;
        private readonly CREDIT.Auth.Core.UnitOfWork.IUnitOfWork _unitOfWorkAuth;
        private readonly IYakeenService _yakeenService;
        private readonly IDakhleeService _dakhleeService;
        private readonly Core.Helpers.IUtilities _utilities;
		private readonly IProviderUserManager _providerUserManager;

		public SubmitFundingCommandHandler(
			IUnitOfWork unitOfWork, Core.Notifications.ISmsNotification smsProvider, Core.Notifications.IEmailNotification emailSender, IMailCreator mailCreator,
			IMediator mediator, AppSettingsConfiguration settings, GlobalInfo globalInfo, IAuthOtpService oTpService,
			Auth.Core.UnitOfWork.IUnitOfWork unitOfWorkAuth, IYakeenService yakeenService,
			IDakhleeService dakhleeService, Core.Helpers.IUtilities utilities, IProviderUserManager providerUserManager)
		{
			_unitOfWork = unitOfWork;
			_smsProvider = smsProvider;
			_emailSender = emailSender;
			_mailCreator = mailCreator;
			_mediator = mediator;
			_settings = settings;
			_globalInfo = globalInfo;
			_oTpService = oTpService;
			_unitOfWorkAuth = unitOfWorkAuth;
			_yakeenService = yakeenService;
			_dakhleeService = dakhleeService;
			_utilities = utilities;
			_providerUserManager = providerUserManager;
		}
		public async Task<SubmitFundingOutput> Handle(SubmitFundingCommand request, CancellationToken token)
        {
            var output = new SubmitFundingOutput();
            if (!request.input.Disclaimer)
                throw new AppException(ExceptionEnum.DisclaimerShouldBeChecked);

            User user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
            if (user == null)
                throw new AppException(ExceptionEnum.UserNotFound);

            await _oTpService.VerifyCreditUserOtpByRefId(request.input.ReferenceId, null, token);
            await _unitOfWorkAuth.CompleteAsync(token);

            //todo: verify nafath here too
            var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(request.input.ExternalId, Constants.ProductTypeId, token);
            if (inquiry == null)
                throw new AppException(ExceptionEnum.ItemNotFound);

            var provider = await _unitOfWork.Provider.GetById(request.input.ProviderId, token);
            if (provider == null)
                throw new AppException(ExceptionEnum.ProviderNotFound);

            var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(request.input.ReferenceId, Constants.ProductTypeId, token);
            if (fundingResponse == null)
                throw new AppException(ExceptionEnum.ItemNotFound);


            var yakeenReqModl = YakeenInfoRequestModel.Create(
                         BirthDate: inquiry.ClientDateOfBirth,
                         ClientId: inquiry.ClientId,
                         Channel: GlobalInfo.Channel,
                         UserId: _globalInfo.UserId,
                         UserName: _globalInfo.UserName
                     );

            var yakeenClientOutput = await _yakeenService.SaudiOrNonSaudiByNin(user.ClientId, inquiry.ClientDateOfBirth, token);
            if (yakeenClientOutput.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
                throw new CREDIT.Auth.Core.Global.AppException(CREDIT.Auth.Core.Enum.AuthExceptionEnum.YakeenClientNotFound);

            var yakeenAddressOutput = await _yakeenService.SaudiOrNonSaudiAddressByNin(user.ClientId, inquiry.ClientDateOfBirth, token);
            if (yakeenAddressOutput.ErrorCode != BaseOutput<PersonNationalAddressInfoOutPutDTO>.ErrorCodes.Success)
                throw new CREDIT.Auth.Core.Global.AppException(CREDIT.Auth.Core.Enum.AuthExceptionEnum.YakeenAddressNotFound);

            var reqModel = new DakhleeInfoRequestModel
            {
                ClientId = _globalInfo.ClientId,
                DakhleeDataNumberOfDaysToInvalidate = _settings.IntegrationSettings.ElmDataThresholdNumberOfDaysToInvalidate
            };
            var dakhleeOutput = await _dakhleeService.GetClientDakhleeData(reqModel, token);
            if (dakhleeOutput.ErrorCode != BaseOutput<DakhleeResponseModel>.ErrorCodes.Success)
                throw new AppException(ExceptionEnum.ElmClientNotFound);


            ApprovementQueue record = await _unitOfWork.ApprovementQueue.GetFirstOrDefault(request.input.ReferenceId, token);
            if (record == null)
            {
                record = Mapper.MapperObject.Mapper.Map<ApprovementQueue>(fundingResponse);
                record.SetCreationData(Constants.ProductTypeId, _utilities.GetServerIp(), inquiry.UserId, inquiry.CreateUserName, fundingResponse.Id);
                record.ErrorCode = -1;
                await _unitOfWork.ApprovementQueue.AddAsync(record, token);
                await _unitOfWork.CompleteAsync(token);
            }
			if (provider.ProviderTypeId == (int)ProviderTypeEnum.Dashboard)
            {
				var providerUsers = await _providerUserManager.GetDashboardProviderUsers(provider.Id);
                if (providerUsers != null && providerUsers.Count() > 0)
                {
                    foreach (var providerUser in providerUsers)
                    {
                        var providerMail = SendEmailInput.Create(

                            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            MailMethodsEnum.NewDashboardRequest,
                            provider.Key,
                            " ", // No quotation number
                            providerUser.Email,
                            CREDIT.Infrastructure.Resources.ResourcesHepler.GetMessage(ProductTypeEnum.PersonalLoan.ToString()),
                            providerUser.Id,
                            providerUser.ClientId,
                            (int)ProductTypeEnum.PersonalLoan
                        );

                        var sendEmail = await _emailSender.SendMailAsync(providerMail, token);
                        if (!sendEmail.IsSuccessStatusCode)
                            throw new AppException(ExceptionEnum.SendMailFailed);
                    }
                }
			}
			string msg_ar = string.Format("عزيزي {0} لقد تم تقديم طلبكم للحصول على {1} {2} بنجاح في {3}  {4}  ", user.UserName, "قرض شخصى  ", fundingResponse.ReferenceId, DateTime.Now.DayOfWeek, DateTime.Now);
            string msg_en = string.Format("Dear {0} Your request for {1} No. {2} has been submitted on the date {3}  {4} . ", user.UserName, "Personal Loan", fundingResponse.ReferenceId, DateTime.Now.DayOfWeek, DateTime.Now);
            await _mediator.Send(new SentToUserQuery(msg_ar, msg_en, fundingResponse.CreateUser, Notification_Type.SubmissionNotification.GetHashCode()), token);

            var smsRes = await SendSmsAsync(user.ClientId, user.Email, user.PhoneNumber, fundingResponse.QuotationNo, SMSMethodEnum.SubmitFunding, token);
            if (!smsRes)
                throw new AppException(ExceptionEnum.SendSmsFailed);

            SendEmailInput model = SendEmailInput.Create(fundingResponse.CreateDate.ToString(), MailMethodsEnum.SubmittedLoanRequest, provider.Key,
                                            fundingResponse.QuotationNo, user.Email,
                                            CREDIT.Infrastructure.Resources.ResourcesHepler.GetMessage(ProductTypeEnum.PersonalLoan.ToString()),
                                            user.Id, user.ClientId, Constants.ProductTypeId);

            var res = await _emailSender.SendMailAsync(model, token);
            if (!res.IsSuccessStatusCode)
                throw new AppException(ExceptionEnum.SendMailFailed);


            var numberOfRows = _unitOfWork.ApprovementQueue.UpdatePaymentStatusByExternalIdAsync(record.ExternalId, true, token);
            var updatedRow = _unitOfWork.FundingResponse.UpdateFundingResponsePaymentStatus(record.ReferenceId, _globalInfo.UserId, true, token);
            await _unitOfWork.CompleteAsync(token);

            output.Success = true;
            return output;
        }

        private async Task<bool> SendSmsAsync(string nin, string email, string mobile, string quotationNo, SMSMethodEnum method, CancellationToken token)
        {
            try
            {
                var smsModel = SmsRequestDto.Create(
                        Email: email,
                        ProductType: (int)ProductTypeEnum.PersonalLoan,
                        QuotationNo: quotationNo,
                        SystemUrl: _settings.SystemUrl.ProfileUrl,
                        PhoneNumber: mobile,
                        //MessageBody: "",
                        SmsTemplate: "SMSSubmittedLoanRequest",
                        Otp: "",
                        Provider: "",
                        Method: method.ToString(),
                        Module: ProductTypeEnum.PersonalLoan.ToString(),
                        Channel: "",
                        ReferenceId: nin,
                        LinkToBeShortened: "",
                        Status: "",
                        BankName: "");
                var res = await _smsProvider.SendSmsAsync(smsModel, token);
                return res.IsSuccessStatusCode;
            }
            catch (Exception e)
            {
                throw new AppException(ExceptionEnum.SendSmsFailed);
            }
        }

    }
}
