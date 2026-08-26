using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Core;
using CREDIT.Core.Dto.Funding.Output;
using CREDIT.Core.Dto.Notification.Output;
using CREDIT.Core.Dto.Integraion.Email;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Dto.Integraion.SMS;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.Notifications;
using CREDIT.Core.Repositories.Base;
using CREDIT.AutoLeasing.Application.Services.UseCases;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Policy;
using System.Threading.Tasks; 
using CREDIT.Core.Entities.CREDIT.Vehicle;
using CREDIT.Core.UnitOfWork;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;
using System.Threading;
using CREDIT.Application.DTO.Dto.Attachment.Input;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Application.DTO.Dto.Notification.Input;
using CREDIT.Application.DTO.Dto.Notification.Output;
using CREDIT.Application.DTO.Dto.Profile.Output;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core.Dto.Integeration.Simah.InPut;
using CREDIT.Integration.Core.Entities.Integeration.Simah;
using CREDIT.Integration.Core.Dto.BlackList;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee.Input;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using CREDIT.Integration.Core.Enum;

using IEmailNotification = CREDIT.Core.Notifications.IEmailNotification;
using ISmsNotification = CREDIT.Core.Notifications.ISmsNotification;
using Notification_Type = CREDIT.Auth.Core.Enum.Notification_Type;
using CREDIT.Auth.Application.Services;
using CREDIT.Auth.Infrastructure.Notification;
using System.Reflection;
using MediatR;

namespace CREDIT.AutoLeasing.Application.Services.UseCases
{
    //public class FundingRequestService : IFundingRequestService
    //{
    //    #region Probs and Contr
    //    private readonly IUnitOfWork _unitOfWork;
    //    private readonly GlobalInfo _globalInfo;
    //    private readonly IYakeenService _yakeenService;
    //    private readonly IDakhleeService _dakhleeService;
    //    private readonly AppSettingsConfiguration _settings;
    //    private readonly IUtilities _utilities;
    //    private readonly IFundingProviderFactory _fundingProviderFactory;
    //    
    //    private readonly ISmsNotification _smsProvider;
    //    private readonly IEmailNotification _emailSender;
    //    private readonly IMediator _mediator;
    //    private readonly CREDIT.Auth.Core.UnitOfWork.IUnitOfWork _unitOfWorkAuth;
    //    private readonly IOtpService _oTpService;
    //    private readonly ISimahService _simahService; 
    //    public FundingRequestService(IUnitOfWork unitOfWork,
    //        IRepository<User> userRepository,
    //        GlobalInfo globalInfo,
    //        IYakeenService yakeenService,
    //        AppSettingsConfiguration settings,
    //        IDakhleeService dakhleeService,
    //        IUtilities utilities,
    //        IFundingProviderFactory fundingProviderFactory,
    //        IFileService fileService,
    //        ISmsNotification smsProvider,
    //        IEmailNotification emailSender,
    //       Mediator mediator,
    //        CREDIT.Auth.Core.UnitOfWork.IUnitOfWork unitOfWorkAuth,
    //        IOtpService otpService,
    //        ISimahService simahService 
    //        )
    //    {
    //        _unitOfWork = unitOfWork;
    //        _globalInfo = globalInfo;
    //        _yakeenService = yakeenService;
    //        _settings = settings;
    //        _dakhleeService = dakhleeService;
    //        _utilities = utilities;
    //        _fundingProviderFactory = fundingProviderFactory;
    //        
    //        _smsProvider = smsProvider;
    //        _emailSender = emailSender; 
    //        _mediator = mediator;
    //        this._unitOfWorkAuth = unitOfWorkAuth;
    //        this._oTpService = otpService;
    //        this._simahService = simahService;
    //    }
    //    #endregion

    //    #region Methods

    //    //public async Task<GetInitialFundingOutputDto> GetInitialFunding(GetInitialFundingInputDto input, int ProductTypeId, CancellationToken token)
    //    //{
    //    //    var output = new GetInitialFundingOutputDto();
    //    //    User user = await _unitOfWork.User.GetFirstOrDefault(input.ClientId, token);

    //    //    var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(input.ExternalId, input.ClientId, ProductTypeId, token);
    //    //    if (inquiry == null)
    //    //        throw new AppException(ExceptionEnum.InquiryNotFound);

    //    //    var provider = await _unitOfWork.Provider.GetById(input.ProviderId.Value, token);
    //    //    if (provider == null)
    //    //        throw new AppException(ExceptionEnum.ProviderNotFound);

    //    //    var fundingProvider = _fundingProviderFactory.Create(provider);
    //    //    if (fundingProvider == null)
    //    //        throw new AppException(ExceptionEnum.ProviderNotFound);

    //    //    VehicleDetail CarDetails = null;
    //    //    if (input.SelectedVehicleId.HasValue)
    //    //        CarDetails = await _unitOfWork.VehicleDetail.GetVehicleDetailByRequestId(input.SelectedVehicleId.Value, token);

    //    //    _unitOfWork.BeginTran();
    //    //    FundingRequest fundingRequest = await SaveFundingRequestEntity(input, inquiry, ProductTypeId,token);

    //    //    string referenceId = _utilities.GetNewReferenceId();
    //    //    InitialFundingRequestDto requestModel = FillInitialFundingRequest(inquiry, CarDetails, referenceId);

    //    //    await SaveInitialFundingRequest(input, inquiry,token);

    //    //    InitialFundingResponseDto result = fundingProvider.GetInitialFunding(requestModel, user?.Id, GlobalInfo.Channel, input.ExternalId, ProductTypeEnum.AutoLeasing, token);
    //    //    if (result == null || result.StatusCode != StatusCodeEnum.Success)
    //    //    {
    //    //        output.StatusCode = StatusCodeEnum.Failure;
    //    //        return output;
    //    //    }

    //    //    FundingResponse fundingResponse = SaveInitialFundingResponse(input, provider, fundingRequest, referenceId, result, ProductTypeId,token);

    //    //    output = PrepareOutput(input, inquiry, provider, CarDetails, referenceId, fundingResponse);
    //    //    _unitOfWork.CommitTran();
    //    //    return output;
    //    //}

    //    //public async Task<GetFundingOutputDto> GetFunding(GetFundingInputDto input, int ProductTypeId, CancellationToken token)
    //    //{
    //    //    var output = new GetFundingOutputDto();
    //    //    User user = await _unitOfWork.User.GetFirstOrDefault(input.ClientId, token);

    //    //    InquiryRequest inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(input.ExternalId, input.ClientId, ProductTypeId, token);
    //    //    if (inquiry == null)
    //    //        throw new AppException(ExceptionEnum.InquiryNotFound);

    //    //    var provider = await _unitOfWork.Provider.GetById(input.ProviderId, token);
    //    //    if (provider == null)
    //    //        throw new AppException(ExceptionEnum.ProviderNotFound);

    //    //    var fundingProvider = _fundingProviderFactory.Create(provider);
    //    //    if (fundingProvider == null)
    //    //        throw new AppException(ExceptionEnum.ProviderNotFound);

    //    //    FundingRequest fundingRequest = await SaveFundingRequestEntity(input, inquiry, ProductTypeId,token);

    //    //    string referenceId = _utilities.GetNewReferenceId();
    //    //    VehicleDetail CarDetails = null;
    //    //    if (input.SelectedVehicleId.HasValue)
    //    //    {
    //    //        CarDetails = await _unitOfWork.VehicleDetail.GetVehicleDetailByRequestId(input.SelectedVehicleId.Value, token);
    //    //    }

    //    //    FundingRequestDto requestModel = FillFundingRequestModel(inquiry, CarDetails, referenceId, token);
    //    //    await GetDakhleeClientDetails(user, inquiry, requestModel,token);
    //    //    await GetSimahReportDetails(user, inquiry, requestModel,token);
    //    //    await FillRequestAttachment(inquiry, provider, requestModel, token);

    //    //    FundingResponseDto result = fundingProvider.GetFunding(requestModel, user?.Id, GlobalInfo.Channel, input.ExternalId, ProductTypeEnum.AutoLeasing, token);
    //    //    if (result == null || result.StatusCode != StatusCodeEnum.Success)
    //    //    {
    //    //        output.StatusCode = StatusCodeEnum.Failure;
    //    //        return output;
    //    //    }

    //    //    FundingResponse fundingResponse = await SaveFundingResponse(provider, fundingRequest, referenceId, result, ProductTypeId,token);
    //    //    if (fundingResponse.Id < 1)
    //    //        throw new AppException(ExceptionEnum.FailedToSavefundingResponse);

    //    //    return PrepareOutput(input, inquiry, provider, CarDetails, referenceId, fundingResponse);
    //    //}








    //    //public async Task<byte[]> GeFundingFile(DownloadFundingDocumentInputDto input, int ProductTypeId, CancellationToken token)
    //    //{
    //    //    byte[] output;
    //    //    var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, ProductTypeId,token);
    //    //    if (fundingResponse == null)
    //    //    {
    //    //        throw new AppException(ExceptionEnum.ItemNotFound);
    //    //    }

    //    //    var attachment = await _unitOfWork.FundingResponseAttachment.GetFirstOrDefault(fundingResponse.Id, input.AttachmentCode, token);
    //    //    if (attachment == null)
    //    //    {
    //    //        throw new AppException(ExceptionEnum.ItemNotFound);
    //    //    }

    //    //    output = _mediator.GetFile(attachment.AttachmentName);
    //    //    if (output == null)
    //    //    {
    //    //        throw new AppException(ExceptionEnum.ItemNotFound);
    //    //    }
    //    //    return output;
    //    //}

    //    public async Task<SendOTPOutputDto> SendOtp(SendOtpInputDto input, int ProductTypeId, CancellationToken token)
    //    {
    //        var output = new SendOTPOutputDto();
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
    //        if (user == null)
    //            throw new AppException(ExceptionEnum.RecordNotExist);

    //        var clientStatus = await _mediator.Send(new GetClientStatusQuery(user.ClientId, GlobalInfo.Channel, GlobalInfo.Lang), token);
    //        if (clientStatus.ErrorCode == BaseOutput<GetClientStatusOutput>.ErrorCodes.Success)
    //        {
    //            if (clientStatus.Result.Blocked)
    //            {
    //                throw new AppException(ExceptionEnum.UserBlackListed);
    //            }
    //        }

    //        var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, ProductTypeId,token);
    //        if (fundingResponse == null)
    //        {
    //            throw new AppException(ExceptionEnum.ItemNotFound);
    //        }

    //        string otp = _utilities.GetOtpRandom().ToString();
    //        if (!await SendOtpSms(otp, user.ClientId, user.Email, user.PhoneNumber,
    //            _globalInfo.LangIsArabic() ? fundingResponse.Provider.NameAr : fundingResponse.Provider.NameEn, 
    //            input.ReferenceId, SMSMethodEnum.SubmitFunding,token))
    //            throw new AppException(ExceptionEnum.SendSmsFailed);

    //        output.Success = true;
    //        output.Otp = otp;
    //        return output;

    //    }
    //    public async Task<VerifyOTPOutputDto> VerifyOtp(VerifyOTPInputDto input, int ProductTypeId, CancellationToken token)
    //    {
    //        var output = new VerifyOTPOutputDto();
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId,token);
    //        if (user == null)
    //            throw new AppException(ExceptionEnum.RecordNotExist);

    //        var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, ProductTypeId,token);
    //        if (fundingResponse == null)
    //            throw new AppException(ExceptionEnum.ItemNotFound);

    //        await _oTpService.VerifyUserOtp(input.ReferenceId, input.Otp,token);
    //        await _unitOfWorkAuth.CompleteAsync(token);
    //        await _unitOfWork.CompleteAsync(token);
    //        output.IsVerified = true;
    //        return output;
    //    }
        
    //    //public async Task<SubmitFundingOutput> SubmitFunding(SubmitFundingInputDto input, int ProductTypeId, CancellationToken token)
    //    //{
    //    //    var output = new SubmitFundingOutput();
    //    //    User user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId,token);
    //    //    if (user == null)
    //    //        throw new AppException(ExceptionEnum.UserNotFound);

    //    //    await _oTpService.VerifyUserOtp(input.ReferenceId, null,token);
    //    //    await _unitOfWorkAuth.CompleteAsync(token);

    //    //    var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(input.ExternalId, ProductTypeId,token);
    //    //    if (inquiry == null)
    //    //        throw new AppException(ExceptionEnum.ItemNotFound);

    //    //    var provider = await _unitOfWork.Provider.GetById(input.ProviderId,token);
    //    //    if (provider == null)
    //    //        throw new AppException(ExceptionEnum.ProviderNotFound);

    //    //    var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, ProductTypeId,token);
    //    //    if (fundingResponse == null)
    //    //        throw new AppException(ExceptionEnum.ItemNotFound);

          
    //    //    var yakeenReqModl = YakeenInfoRequestModel.Create(
    //    //               BirthDate: inquiry.ClientDateOfBirth,
    //    //               ClientId: inquiry.ClientId,
    //    //               Channel: GlobalInfo.Channel,
    //    //               UserId: _globalInfo.UserId,
    //    //               UserName: _globalInfo.UserName
    //    //           );
             

    //    //    var yakeenClientOutput = await _yakeenService.SaudiOrNonSaudiByNin(user.ClientId, inquiry.ClientDateOfBirth,token);
    //    //    if (yakeenClientOutput.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
    //    //        throw new CREDIT.Auth.Core.Global.AppException(CREDIT.Auth.Core.Enum.ExceptionEnum.YakeenClientNotFound);

    //    //    var yakeenAddressOutput = await _yakeenService.SaudiOrNonSaudiAddressByNin(user.ClientId, inquiry.ClientDateOfBirth,token);
    //    //    if (yakeenAddressOutput.ErrorCode != BaseOutput<PersonNationalAddressInfoOutPutDTO>.ErrorCodes.Success)
    //    //        throw new CREDIT.Auth.Core.Global.AppException(CREDIT.Auth.Core.Enum.ExceptionEnum.YakeenAddressNotFound);

    //    //    var reqModel = new DakhleeInfoRequestModel
    //    //    {
    //    //        ClientId = _globalInfo.ClientId,
    //    //        DakhleeDataNumberOfDaysToInvalidate = _settings.IntegrationSettings.ElmDataThresholdNumberOfDaysToInvalidate
    //    //    };
    //    //    var dakhleeOutput = await _dakhleeService.GetClientDakhleeData(reqModel,token);
    //    //    if (dakhleeOutput.ErrorCode != BaseOutput<DakhleeResponseModel>.ErrorCodes.Success)
    //    //        throw new AppException(ExceptionEnum.ElmClientNotFound);


    //    //    ApprovementQueue record = await _unitOfWork.ApprovementQueue.GetFirstOrDefault(input.ReferenceId,token);
    //    //    if (record != null)
    //    //    {
    //    //        throw new AppException(ExceptionEnum.ItemAlreadyExist);
    //    //    }
    //    //    else
    //    //    {
    //    //        record = Mapper.MapperObject.Mapper.Map<ApprovementQueue>(fundingResponse);
    //    //        record.SetCreationData(ProductTypeId, _utilities.GetServerIP(), inquiry.UserId, inquiry.CreateUserName, fundingResponse.Id);

    //    //        await _unitOfWork.ApprovementQueue.AddAsync(record,token);
    //    //        await _unitOfWork.CompleteAsync(token);
    //    //    }

    //    //    string msg_ar = string.Format("عزيزي {0} لقد تم تقديم طلبكم للحصول على {1} {2} بنجاح في {3}  {4}  ", user.UserName, "قرض سيارة", fundingResponse.ReferenceId, DateTime.Now.DayOfWeek, DateTime.Now);
    //    //    string msg_en = string.Format("Dear {0} Your request for {1} No. {2} has been submitted on the date {3}  {4} . ", user.UserName, "Home Loan", fundingResponse.ReferenceId, DateTime.Now.DayOfWeek, DateTime.Now);
    //    //    await _notificationService.SentToUser(msg_ar, msg_en, fundingResponse.CreateUser, Notification_Type.SubmissionNotification.GetHashCode(),token);


    //    //    var smsRes = SendSms(user.ClientId, user.Email, user.PhoneNumber, fundingResponse.QuotationNo, SMSMethodEnum.SubmitFunding, token);
    //    //    if (!smsRes)
    //    //        throw new AppException(ExceptionEnum.SendSmsFailed);


    //    //    SendEmailInput model = SendEmailInput.Create(fundingResponse.CreateDate.ToString(), MailMethodsEnum.SubmittedLoanRequest, provider.Key,
    //    //                                    fundingResponse.QuotationNo, user.Email,
    //    //                                    CREDIT.Infrastructure.Resources.ResourcesHepler.GetMessage(ProductTypeEnum.AutoLeasing.ToString()),
    //    //                                    user.Id, user.ClientId, (int)ProductTypeEnum.AutoLeasing);

    //    //    bool res = await _emailSender.SendMailAsync(model,token);
    //    //    if (!res)
    //    //        throw new AppException(ExceptionEnum.SendMailFailed);

    //    //    output.Success = true;
    //    //    return output;
    //    //}
        
    //    public async Task<List<GetActiveFundingRequestsOutputDto>> GetActiveFundingRequests(int ProductTypeId, CancellationToken token)
    //    {
    //        var output = new List<GetActiveFundingRequestsOutputDto>();
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId,token);
    //        if (user is null)
    //            throw new AppException(ExceptionEnum.UserNotFound);

    //        List<FundingResponse> activeFundingRequests = await _unitOfWork.FundingResponse.GetAllFundingByUserIdAsync(_globalInfo.UserId, ProductTypeId,token);
    //        return Mapper.MapperObject.Mapper.Map<List<GetActiveFundingRequestsOutputDto>>(activeFundingRequests);

    //    }
    //    public async Task<NotificationOutputDto> GetFundingByNotification(FundingResponseDto input, int ProductTypeId, CancellationToken token)
    //    {
    //        var output = new NotificationOutputDto();

    //        if (input is null)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="Request" ,
    //                    Message="Request message is null" } };
    //            return output;
    //        }

    //        if (string.IsNullOrEmpty(input.ReferenceId))
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="ReferenceId" ,
    //                    Message="ReferenceId is null" } };
    //            return output;
    //        }

    //        if (string.IsNullOrEmpty(input.QuotationNo))
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="QuotationNo" ,
    //                    Message="QuotationNo is null" } };
    //            return output;
    //        }



    //        if (input.QuotationExpiryDate == null)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="QuotationExpiryDate" ,
    //                    Message="QuotationExpiryDate is null" } };
    //            return output;
    //        }

    //        if (input.LoanStartDate == null)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="LoanStartDate" ,
    //                    Message="LoanStartDate is null" } };
    //            return output;
    //        }

    //        if (input.LoanEndDate == null)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="LoanEndDate" ,
    //                    Message="LoanEndDate is null" } };
    //            return output;
    //        }



    //        var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, ProductTypeId,token);
    //        if (fundingResponse == null)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="ReferenceId" ,
    //                    Message="ReferenceId is not valid" } };
    //            return output;
    //        }

    //        Mapper.MapperObject.Mapper.Map(input, fundingResponse);
    //        if (input.Attachmentfromfinanceprovider.Any())
    //        {
    //            fundingResponse.Attachmentfromfinanceprovider = new List<FundingResponseAttachment>();
    //            foreach (var item in input.Attachmentfromfinanceprovider)
    //            {
    //                var attach = new FundingResponseAttachment
    //                {
    //                    AttachmentCode = item.AttachmentCode,
    //                    CreateUser = _globalInfo.UserId,
    //                    CreateDate = DateTime.Now,
    //                    AttachmentType = FromAttachmentTypeEnum.FromProvider
    //                };
    //                attach.AttachmentName = UploadfundingResponseFile(item);
    //                if (string.IsNullOrEmpty(attach.AttachmentName))
    //                {
    //                    throw new AppException(ExceptionEnum.FailedToSavefundingResponse);
    //                }
    //                fundingResponse.Attachmentfromfinanceprovider.Add(attach);
    //            }
    //        }
    //        if (input.AttachmentToUploadByClient.Any())
    //        {
    //            fundingResponse.AttachmentToUploadByClient = new List<RequestedProviderAttachment>();
    //            foreach (var item in input.AttachmentToUploadByClient)
    //            {
    //                var attach = RequestedProviderAttachment.Create(Convert.ToInt32(fundingResponse.ProviderId), item.AttachmentCode.Value, _globalInfo.UserId,
    //                    item.AttachmentNameAr, item.AttachmentNameEn, fundingResponse?.ExternalId, fundingResponse?.ReferenceId);

    //                fundingResponse.AttachmentToUploadByClient.Add(attach);
    //            }
    //        }

    //        await _unitOfWork.CompleteAsync(token);

    //        string msg_ar = $"  عزيزي، لقد تلقيت عروض تمويلية جديدة لطلبك تمويل سيارة رقم {fundingResponse.ReferenceId}، انقر هنا للأطلاع عليها. ";
    //        string msg_en = $"Dear you have received new finance quotations for your Autoleasing Loan #Request_number {fundingResponse.ReferenceId}, click here to see your quotations";

    //        await _mediator.Send(new SentToUserQuery(msg_ar, msg_en, fundingResponse.CreateUser, Notification_Type.QuotationNotification.GetHashCode()),token);
    //        return output;
    //    }
    //    public async Task<UpdateInitialFundingOutputDto> UpdateInitialFundingRequest(UpdateInitialFundingInputDto input, int ProductTypeId, CancellationToken token)
    //    {
    //        var output = new UpdateInitialFundingOutputDto();
    //        var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(input.ExternalId, ProductTypeId,token);
    //        if (inquiry == null)
    //        {
    //            throw new AppException(ExceptionEnum.ExternalIdNotExist);
    //        }

    //        var initialFundingRequest = await _unitOfWork.InitialFundingRequest.GetFirstOrDefault(input.ExternalId, ProductTypeId,token);
    //        if (initialFundingRequest != null)
    //        {
    //            initialFundingRequest.BaiscMonthlySalary = input.BaiscMonthlySalary;
    //            initialFundingRequest.FinancePeriod = input.FinancePeriod;
    //        }

    //        inquiry.BaiscMonthlySalary = input.BaiscMonthlySalary;
    //        inquiry.FinancePeriod = input.FinancePeriod;
    //        await _unitOfWork.CompleteAsync(token);

    //        output.Status = true;
    //        return output;
    //    }

    //    //public async Task<CheckoutFundingOutputDto> CheckoutFunding(CheckoutFundingInputDto input, int ProductTypeId, CancellationToken token)
    //    //{
    //    //    var output = new CheckoutFundingOutputDto();
    //    //    if (!input.Disclaimer)
    //    //        throw new AppException(ExceptionEnum.DisclaimerError);

    //    //    User user = await _unitOfWork.User.GetFirstOrDefault(input.ClientId,token);
    //    //    if (user is null)
    //    //        throw new AppException(ExceptionEnum.UserNotFound);

    //    //    var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(input.ExternalId, ProductTypeId,token);
    //    //    if (inquiry == null)
    //    //        throw new AppException(ExceptionEnum.ExternalIdNotExist);

    //    //    var fundingRequest = await _unitOfWork.FundingRequest.GetFirstOrDefault(input.ExternalId, input.ClientId, ProductTypeId,token);
    //    //    if (fundingRequest == null)
    //    //        throw new AppException(ExceptionEnum.ExternalIdNotExist);

    //    //    var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, input.ExternalId, ProductTypeId, token);
    //    //    if (fundingResponse == null)
    //    //        throw new AppException(ExceptionEnum.ExternalIdNotExist);

    //    //    output = Mapper.MapperObject.Mapper.Map<CheckoutFundingOutputDto>(fundingResponse);
    //    //    output.ProductTypeId = inquiry.ProductTypeId;

    //    //    output.FullName = inquiry?.FirstNameEn + " " + inquiry?.MiddelNameEn + " " + inquiry?.LastNameEn;
    //    //    output.Logo = fundingResponse.ProviderName;
    //    //    if (!String.IsNullOrEmpty(inquiry?.QuotationPdf))
    //    //    {
    //    //        output.PDFQuotation = inquiry.QuotationPdf;
    //    //    }

    //    //    if (fundingRequest.SelectedVehicleId != null)
    //    //    {
    //    //        var vechileDetails = await _unitOfWork.VehicleDetail.GetVehicleDetailByRequestId(fundingRequest.SelectedVehicleId.Value,token);
    //    //        if (vechileDetails != null)
    //    //        {
    //    //            output.VehicleDetail = Mapper.MapperObject.Mapper.Map<VehicleDetailOutputDto>(vechileDetails);
    //    //            output.VehicleDetail.VehicleModelCode = inquiry.VehicleModelId.Value;
    //    //            output.VehicleDetail.VehicleMakerCode = inquiry.VehicleMakerId.Value;
    //    //            output.VehicleDetail.VehicleModelYear = inquiry.VehicleModelYear.Value;
    //    //            output.VehicleDetail.VehicleModel = GlobalInfo.Lang == "ar" ? inquiry.VehicleModel.NameAr : inquiry.VehicleModel.NameEn;
    //    //            output.VehicleDetail.VehicleMaker = GlobalInfo.Lang == "ar" ? inquiry.VehicleMaker.NameAr : inquiry.VehicleMaker.NameEn;
    //    //        }
    //    //    }
    //    //    else
    //    //    {
    //    //        output.VehicleDetail = new VehicleDetailOutputDto
    //    //        {
    //    //            //VehicleMaker = inquiry.VehicleMaker.NameEn,
    //    //            //VehicleModel = inquiry.VehicleModel.NameEn,
    //    //            VehicleModelCode = inquiry.VehicleModelId.Value,
    //    //            VehicleMakerCode = inquiry.VehicleMakerId.Value,
    //    //            VehicleModelYear = inquiry.VehicleModelYear.Value,
    //    //            VehicleValue = inquiry.VehicleValue,
    //    //            StructureNo = inquiry.StructureNo,
    //    //            QuotationPdf = inquiry.QuotationPdf,
    //    //            VehicleModel = GlobalInfo.Lang == "ar" ? inquiry.VehicleModel.NameAr : inquiry.VehicleModel.NameEn,
    //    //            VehicleMaker = GlobalInfo.Lang == "ar" ? inquiry.VehicleMaker.NameAr : inquiry.VehicleMaker.NameEn
    //    //        };
    //    //    }

    //    //    return output;
    //    //}

    //    public UploadAccountStatementOutputDto UploadAccountStatement(IFormFile file, string referenceId)
    //    {
    //        throw new NotImplementedException();
    //    }
    //    public async Task<NotificationOutputDto> ProductDeliverNotification(ProductDeliverNotificationInputDto input, CancellationToken token)
    //    {
    //        NotificationOutputDto output = new NotificationOutputDto { ReferenceId = input.ReferenceId };
    //        if (input == null)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="Request" ,
    //                    Message="Request message is null" } };
    //            return output;
    //        }

    //        if (string.IsNullOrEmpty(input.ReferenceId))
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="ReferenceId" ,
    //                    Message="ReferenceId is null" } };
    //            return output;
    //        }

    //        if (input.StatusCode == null || input.StatusCode < 1)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="StatusCode" ,
    //                    Message="StatusCode is null" } };
    //            return output;
    //        }

    //        if (input.StatusCode == 1 && input.TransferDate == null)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="TransferDate" ,
    //                    Message="TransferDate is null" } };
    //            return output;
    //        }

    //        var product = await _unitOfWork.UserVehcile.GetUserVehcileByReferenceId(input.ReferenceId,token);
    //        if (product == null)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="ReferenceId" ,
    //                    Message="ReferenceId not valid" } };
    //            return output;
    //        }

    //        Mapper.MapperObject.Mapper.Map(input, product);

    //        await _unitOfWork.CompleteAsync(token);


    //        string msg_ar = $"عزيزي، لقدتمت الموافقة  على طلبك للحصول على طلبك تمويل سيارة من {product.ProviderName}. ";
    //        string msg_en = $"Dear, Your finance request Autoleasing Loan has been Accepted by {product.ProviderName}. ";

    //        await _mediator.Send(new SentToUserQuery(msg_ar, msg_en, product.CreateUser, Notification_Type.ProductDelivered.GetHashCode()), token);

    //        output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Success;
    //        return output;
    //    }
    //    public async Task<NotificationOutputDto> CommissionTransferNotification(CommissionTransferNotificationInputDto input, CancellationToken token)
    //    {
    //        NotificationOutputDto output = new NotificationOutputDto { ReferenceId = input.ReferenceId };
    //        if (input == null)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="Request" ,
    //                    Message="Request message is null" } };
    //            return output;
    //        }

    //        if (string.IsNullOrEmpty(input.ReferenceId))
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="ReferenceId" ,
    //                    Message="ReferenceId is null" } };
    //            return output;
    //        }

    //        if (input.StatusCode == null || input.StatusCode < 1)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="StatusCode" ,
    //                    Message="StatusCode is null" } };
    //            return output;
    //        }

    //        if (input.StatusCode == 1 && input.TransferDate == null)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="TransferDate" ,
    //                    Message="TransferDate is null" } };
    //            return output;
    //        }

    //        var loanRequest = await _unitOfWork.UserVehcile.GetUserVehcileByReferenceId(input.ReferenceId, token);
    //        if (loanRequest == null)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="ReferenceId" ,
    //                    Message="ReferenceId not valid" } };
    //            return output;
    //        }


    //        await _unitOfWork.CompleteAsync(token);


    //        output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Success;
    //        return output;
    //    }
    //    public async Task<CanGetFundingOutputDto> CanGetFunding(CanGetFundingInputDto input, CancellationToken token)
    //    {
    //        var output = new CanGetFundingOutputDto();
            
    //        (bool hasActiveFundings, int remainingHours, string productName) ActiveProducts = 
    //            await HasActiveFundings(input.ClientId,token);

    //        if (ActiveProducts.hasActiveFundings)
    //        {
    //            //Has Active Product
    //            output.CanGetFunding = false;
    //            output.RemainingHoursToGetFunding = ActiveProducts.remainingHours;
    //            output.productName = ActiveProducts.productName;
    //            output.ResultCode = CanGetFundingEnum.HasActiveProducts;
    //            return output;

    //        }
    //        else
    //        {

    //            var inquiry = await _unitOfWork.InquiryRequest.GetInquiryRequestByProductID(input.ProductId, input.ClientId,token);
    //            if (inquiry == null)
    //            {
    //                output.CanGetFunding = true;
    //                output.ResultCode = CanGetFundingEnum.Success;
    //                return output;
    //            }
    //            else
    //            {


    //                List<FundingResponse> fundingResponses = await _unitOfWork.FundingResponse.GetLastActiveQuotationsByInquiryId(inquiry.Id,token);
    //                if (fundingResponses != null && fundingResponses.Count > 0)//Has Active Quotations
    //                {
    //                    output.CanGetFunding = true;
    //                    output.ResultCode = CanGetFundingEnum.HasActiveQuotations;
    //                    output.HasActiveQuotations = true;
    //                    output.ActiveQuotations = Mapper.MapperObject.Mapper.Map<List<CheckoutFundingOutputDto>>(fundingResponses);
    //                    return output;
    //                }
    //                else
    //                {
    //                    output.CanGetFunding = true;
    //                    output.ResultCode = CanGetFundingEnum.Success;
    //                    return output;
    //                }

    //            }
    //        }
    //    }
    //    #endregion
    //    public async Task<UploadAttachmentOutputDto> UploadFundingFiles(List<UploadFundingAttachmentInputDto> input, CancellationToken token)
    //    {
    //        var output = new UploadAttachmentOutputDto();
    //        var requestedAttachmentsByProvider = await _unitOfWork.RequestedProviderAttachment.GetAllRequestedFiles(input[0].ProviderId, input[0]?.ExternalId, token);
    //        if (requestedAttachmentsByProvider == null)
    //            throw new AppException(ExceptionEnum.NoProviderRequestedFilesExisted);
    //        //validate every uploaded file with every requested attachment from provider.
    //        foreach (var item in input)
    //        {
    //            if (requestedAttachmentsByProvider.First(x => x.AttachmentCode == item.AttachmentCode) == null)
    //            {
    //                throw new AppException(CREDIT.Core.Enum.ExceptionEnum.NoProviderRequestedFilesExisted);
    //            }
    //        }
    //        foreach (var item in requestedAttachmentsByProvider)
    //        {
    //            var filename = input.First(x => x.AttachmentCode == item.AttachmentCode).FileName;
    //            if (_mediator.CopyFileToActualFolder(filename, _mediator.GetTempAttachmentPath(),
    //                _mediator.GetActualAttachmentPath()))
    //            {
    //                _mediator.DeleteFileFromTempFolder(filename);
    //                await _unitOfWork.RequestedProviderAttachment.SetRequestedFileIsUploaded((int)item.Id,token);
    //                await _unitOfWork.CompleteAsync(token);
    //            }
    //        }
    //        output.Submitted = true;
    //        return output;
    //    }
    //    #region Helper Functions


    //    private string UploadfundingResponseFile(AttachmentDto item)
    //    {
    //        if (item.AttachmentFile == null && item.AttachmentFileName != null)
    //        {
    //            using (MemoryStream ms = new MemoryStream())
    //            using (HttpClient client = new HttpClient())
    //            {
    //                client.GetStreamAsync(item.AttachmentFileName).Result.CopyTo(ms);
    //                item.AttachmentFile = ms.ToArray();
    //            }
    //        }
    //        if (item.AttachmentFile == null)
    //            return null;

    //        var attachName = _mediator.UploadFile(item.AttachmentFile, item.AttachmentNameEn);
    //        return attachName;
    //    }
    //    private async Task<bool> SendOtpSms(string otp, string clientId, string email, string phoneNumber, string provider, string referenceId, SMSMethodEnum method, CancellationToken token)
    //    {
    //        UserOTP newOtp = UserOTP.CreateUserOTP(method.ToString(), clientId, phoneNumber, email, otp,
    //            _settings.ExpirySettings.OtpExpiryDateMinutes == 0 ? 5 : _settings.ExpirySettings.OtpExpiryDateMinutes);

    //        var smsModel = SmsRequestDto.Create(email, ProductTypeEnum.AutoLeasing.GetHashCode(), "",
    //                   "", phoneNumber,otp, "SMSSubmitLoanRequest", otp, provider, method.ToString(),
    //                   ProductTypeEnum.AutoLeasing.ToString(), "", clientId, "", "", provider);
             
    //        var smsOutput = _smsProvider.SendSmsAsync(smsModel,token).Result;
    //        if (smsOutput)
    //        {
    //            await _unitOfWorkAuth.UserOTP.AddAsync(newOtp,token);
    //            await _unitOfWorkAuth.CompleteAsync(token);
    //            return true;
    //        }
    //        return false;
    //    }
    //    #endregion
    //    public async Task<NotificationOutputDto> ExtractingPlateAndFormFromTrafficNotification(ExtractingPlateInputDto input, CancellationToken token)
    //    {
    //        NotificationOutputDto output = new NotificationOutputDto { ReferenceId = input.ReferenceId };
    //        if (input == null)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="Request" ,
    //                    Message="Request message is null" } };
    //            return output;
    //        }

    //        if (string.IsNullOrEmpty(input.ReferenceId))
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="ReferenceId" ,
    //                    Message="ReferenceId is null" } };
    //            return output;
    //        }

    //        if (input.StatusCode == null || input.StatusCode < 1)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="StatusCode" ,
    //                    Message="StatusCode is null" } };
    //            return output;
    //        }

    //        if (input.StatusCode == 1 && input.Date == null)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="Date" ,
    //                    Message="Date is null" } };
    //            return output;
    //        }

    //        if (input.StatusCode == 1 && input.EstimatedVehicleDeliveryTime == null)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="EstimatedVehicleDeliveryTime" ,
    //                    Message="EstimatedVehicleDeliveryTime is null" } };
    //            return output;
    //        }
    //        var product = await _unitOfWork.UserVehcile.GetUserVehcileByReferenceId(input.ReferenceId,token);
    //        if (product == null)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="ReferenceId" ,
    //                    Message="ReferenceId not valid" } };
    //            return output;
    //        }

    //        Mapper.MapperObject.Mapper.Map(input, product);

    //        await _unitOfWork.CompleteAsync(token);

    //        string msg_ar = "عزيزى التاريخ المتوقع لاستلام سيارتك هو  " + input.EstimatedVehicleDeliveryTime + " و رقم اللوحة الخاص بك هو  " + input.VehicleId;
    //        string msg_en = "Dear, Estimated DeliveryTime for your Vehicle is " + input.EstimatedVehicleDeliveryTime + " and you plate number is " + input.VehicleId;
    //        await _mediator.Send(new SentToUserQuery(msg_ar, msg_en, product.CreateUser, 
    //            Notification_Type.ProductDelivered.GetHashCode()),token);

    //        output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Success;
    //        return output;

    //    }

    //    public async Task<NotificationOutputDto> CarDeliverdNotification(CarDeliverdInputDto input, CancellationToken token)
    //    {

    //        NotificationOutputDto output = new NotificationOutputDto { ReferenceId = input.ReferenceId };
    //        if (input == null)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="Request" ,
    //                    Message="Request message is null" } };
    //            return output;
    //        }

    //        if (string.IsNullOrEmpty(input.ReferenceId))
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="ReferenceId" ,
    //                    Message="ReferenceId is null" } };
    //            return output;
    //        }

    //        if (input.StatusCode == null || input.StatusCode < 1)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="StatusCode" ,
    //                    Message="StatusCode is null" } };
    //            return output;
    //        }

    //        if (input.StatusCode == 1 && input.DeliveredDate == null)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="Date" ,
    //                    Message="Date is null" } };
    //            return output;
    //        }


    //        var product = await _unitOfWork.UserVehcile.GetUserVehcileByReferenceId(input.ReferenceId,token);
    //        if (product == null)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="ReferenceId" ,
    //                    Message="ReferenceId not valid" } };
    //            return output;
    //        }

    //        Mapper.MapperObject.Mapper.Map(input, product);

    //        await _unitOfWork.CompleteAsync(token);


    //        string msg_en = "Dear, Your Vehicle has been delivered at " + input.DeliveredDate;
    //        string msg_ar = "عزيزى العميل لقد تم استلام سيارتك فى تاريخ " + input.DeliveredDate;

    //        await _mediator.Send(new SentToUserQuery(msg_ar, msg_en, product.CreateUser, Notification_Type.ProductDelivered.GetHashCode()), token);

    //        output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Success;
    //        return output;
    //    }

    //    private async Task<(bool hasActiveFundings, int remainingHours, string product)> HasActiveFundings(string clientId, CancellationToken token)
    //    {
    //        bool hasActiveFundings = true;
    //        int remainingHours = default(int);
    //        string productName = string.Empty;

    //        var logs = await _unitOfWork.ApprovementQueue.GetActiveFundings(clientId, _settings.ExpirySettings.CanGetFunding,token);

    //        if (logs.Count == 0)
    //        {
    //            hasActiveFundings = false;
    //        }
    //        else
    //        {
    //            var firstLog = logs.First();
    //            remainingHours = _settings.ExpirySettings.CanGetFunding - DateTime.Now.Subtract((DateTime)logs.First().CreateDate).Hours;
    //            productName = GlobalInfo.Lang == "ar" ? firstLog.ProductType.NameAr.ToString() : firstLog.ProductType.NameEn.ToString();
    //        }

    //        (bool hasActiveFundings, int remainingHours, string product) val = (hasActiveFundings, remainingHours, productName);
    //        return val;
    //    }
    //    private string GetSourceDatabaseNames()
    //    {
    //        System.Data.Common.DbConnectionStringBuilder builder = new System.Data.Common.DbConnectionStringBuilder();

    //        builder.ConnectionString = _settings.ConnectionStrings.NAQDIDB;
    //        string NAQDIPersonalLoanDBName = builder["Initial Catalog"] as string;

    //        builder.ConnectionString = _settings.ConnectionStrings.NAQDICreditCardDB;
    //        string NAQDICreditCardDBName = builder["Initial Catalog"] as string;

    //        builder.ConnectionString = _settings.ConnectionStrings.NAQDIAutoLeasingDB;
    //        string NAQDIAutoLeasingDBName = builder["Initial Catalog"] as string;

    //        builder.ConnectionString = _settings.ConnectionStrings.NAQDIPropertyLoanDB;
    //        string NAQDIPropertyLoanDBName = builder["Initial Catalog"] as string;

    //        return string.Join(",", NAQDIPersonalLoanDBName, NAQDICreditCardDBName, NAQDIAutoLeasingDBName, NAQDIPropertyLoanDBName);
    //    }

    //}
}