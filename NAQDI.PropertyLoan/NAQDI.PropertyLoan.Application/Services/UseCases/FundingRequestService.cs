using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using System;
using System.Threading.Tasks;
using CREDIT.Core.Repositories.Base;
using CREDIT.Core;
using CREDIT.Core.Enum;
using CREDIT.PropertyLoan.Application.Services.UseCases;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.IO;
using System.Net;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Infrastructure.Resources; 
using CREDIT.Auth.Core.Helpers;
using IUtilities = CREDIT.Core.Helpers.IUtilities;
using CREDIT.Core.Entities.Notifications;
using System.Linq;
using Microsoft.AspNetCore.Mvc; 
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Auth.Core.Enum;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;
using System.Text.Json.Serialization;
using Newtonsoft.Json;
using Microsoft.EntityFrameworkCore;
using CREDIT.Core.Entities.Watheq;
using CREDIT.Core.Dto.Integraion.Wathq;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Notifications;
using CREDIT.Core.Dto.Integraion.Email;
using CREDIT.Core.Dto.Integraion.SMS;
using CREDIT.Core.Entities.Property;
using CREDIT.Core.Dto.Integraion.Akar;
using CREDIT.Core.Entities.Lookups;
using System.Threading;
using Newtonsoft.Json.Linq;
using CREDIT.Application.DTO.Dto.Attachment.Input;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Application.DTO.Dto.Notification.Output;
using CREDIT.Application.DTO.Dto.Notification.Input;
using CREDIT.Application.DTO.Dto.Profile.Output;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee.Input;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen;
using CREDIT.Integration.Core.Entities.Integeration.Simah;
using CREDIT.Integration.Core.Dto.Integeration.Simah.InPut;
using CREDIT.Auth.Infrastructure.Notification;
using CREDIT.Integration.Core.Enum;

using IEmailNotification = CREDIT.Core.Notifications.IEmailNotification;
using ISmsNotification = CREDIT.Core.Notifications.ISmsNotification;
using CREDIT.Auth.Application.Services;
using MediatR;

namespace CREDIT.PropertyLoan.Application.Services.UseCases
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
    //         IMediator mediator,
    //         CREDIT.Auth.Core.UnitOfWork.IUnitOfWork unitOfWorkAuth,
    //         IOtpService otpService,
    //          ISimahService simahService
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
    //    //public async Task<GetInitialFundingOutputDto> GetInitialFunding(GetInitialFundingInputDto input, int productTypeId, CancellationToken token)
    //    //{
    //    //    var output = new GetInitialFundingOutputDto();
    //    //    User user = await _unitOfWork.User.GetFirstOrDefault(input.ClientId , token);

    //    //    var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(input.ExternalId, input.ClientId, productTypeId, token);
    //    //    if (inquiry == null)
    //    //        throw new AppException(ExceptionEnum.InquiryNotFound);


    //    //    var provider = await _unitOfWork.Provider.GetById(input.ProviderId.Value , token);
    //    //    if (provider == null)
    //    //        throw new AppException(ExceptionEnum.ProviderNotFound);


    //    //    var fundingProvider = _fundingProviderFactory.Create(provider);
    //    //    if (fundingProvider == null)
    //    //        throw new AppException(ExceptionEnum.ProviderNotFound);

    //    //    _unitOfWork.BeginTran();
    //    //    FundingRequest fundingRequest = await SaveFundingResquestEntity(input, inquiry, productTypeId,token);
    //    //    string referenceId;
    //    //    InitialFundingRequestDto requestModel;
    //    //    FillInitialFundingRequestDto(input, inquiry, out referenceId, out requestModel,token);

    //    //    await SaveInitialFundingRequest(input, inquiry, requestModel,token);

    //    //    InitialFundingResponseDto result = fundingProvider.GetInitialFunding(requestModel, user?.Id, GlobalInfo.Channel, input.ExternalId,  ProductTypeEnum.PropertyLoan , token);
    //    //    if (result == null || result.StatusCode != StatusCodeEnum.Success)
    //    //    {
    //    //        throw new AppException(ExceptionEnum.FailedToGetFunding);
    //    //    }

    //    //    await SaveInitialFundingResponse(input, provider, fundingRequest, referenceId, result,token);

    //    //    output = PrepareInitialFundingOutput(provider, referenceId, result);
    //    //    return output;
    //    //}


    //    //public async Task<GetFundingOutputDto> GetFunding(GetFundingInputDto input, int productTypeId, CancellationToken token)
    //    //{
    //    //    var output = new GetFundingOutputDto();
    //    //    User user = await _unitOfWork.User.GetFirstOrDefault(input.ClientId , token);
    //    //    if (user == null)
    //    //        throw new AppException(ExceptionEnum.UserNotFound);

    //    //    var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(input.ExternalId, input.ClientId, productTypeId , token);
    //    //    if (inquiry == null)
    //    //        throw new AppException(ExceptionEnum.InquiryNotFound);

    //    //    var provider = await _unitOfWork.Provider.GetById(input.ProviderId, token);
    //    //    if (provider == null)
    //    //        throw new AppException(ExceptionEnum.ProviderNotFound);


    //    //    var fundingProvider = _fundingProviderFactory.Create(provider);
    //    //    if (fundingProvider == null)
    //    //    {
    //    //        throw new AppException(ExceptionEnum.ProviderNotFound);
    //    //    }

    //    //    FundingRequest fundingRequest = await SaveFundingRequestEntity(input, inquiry, productTypeId,token);

    //    //    FundingRequestDto requestModel = Mapper.MapperObject.Mapper.Map<FundingRequestDto>(inquiry);
    //    //    requestModel.ReferenceId = _utilities.GetNewReferenceId();

    //    //    await GetDakhleeClientDetails(user, inquiry, requestModel,token);
    //    //    await GetSimahReportDetails(user, inquiry, requestModel,token);

    //    //    //add requested attachments by client.
    //    //    await FillRequestDtoAttachments(inquiry, provider, requestModel,token);

    //    //    FillAqarDetails(input, inquiry, requestModel,token);

    //    //    FundingResponseDto result = fundingProvider.GetFunding(requestModel, user?.Id, GlobalInfo.Channel, input.ExternalId, ProductTypeEnum.PropertyLoan,token);
    //    //    if (result == null || result.StatusCode != StatusCodeEnum.Success)
    //    //        throw new AppException(ExceptionEnum.FailedToGetFunding);

    //    //    await SaveFundingResponse(inquiry, provider, fundingRequest, requestModel, result,token);

    //    //    output = PrepareOutput(provider, requestModel, result);
    //    //    return output;
    //    //}

    //    //public async Task<byte[]> GeFundingFile(DownloadFundingDocumentInputDto input, int productTypeId, CancellationToken token)
    //    //{
    //    //    byte[] output;
    //    //    var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, productTypeId,token);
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
    //    public async Task<SendOTPOutputDto> SendOtp(SendOtpInputDto input, int productTypeId, CancellationToken token)
    //    {
    //        var output = new SendOTPOutputDto();
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId,token);
    //        if (user == null)
    //            throw new AppException(ExceptionEnum.RecordNotExist);

    //        var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, productTypeId,token);
    //        if (fundingResponse == null)
    //        {
    //            throw new AppException(ExceptionEnum.ItemNotFound);
    //        }

    //        var userIban = await _unitOfWork.UserIban.GetUserIban(input.ExternalId, fundingResponse.ProviderId,token);
    //        if (userIban == null)
    //        {
    //            throw new AppException(ExceptionEnum.IBANNotFound);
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

    //    //public async Task<SubmitIBANOutputDto> SubmitIban(SubmitIBANInputDto input, int productTypeId, CancellationToken token)
    //    //{
    //    //    var output = new SubmitIBANOutputDto();
    //    //    var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId,token);
    //    //    if (user == null)
    //    //        throw new AppException(ExceptionEnum.RecordNotExist);

    //    //    var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, productTypeId,token);
    //    //    if (fundingResponse == null)
    //    //        throw new AppException(ExceptionEnum.ItemNotFound);

    //    //    var provider = await _unitOfWork.Provider.GetById(input.ProviderId,token);
    //    //    if (provider == null)
    //    //        throw new AppException(ExceptionEnum.ProviderNotFound);

    //    //    if (!_utilities.ValidateIban(input.Iban))
    //    //        throw new AppException(ExceptionEnum.IbanNotValid);

    //    //    var userIban = await _unitOfWork.UserIban.GetUserIban(input.ExternalId, provider.Id,token);
    //    //    if (userIban != null)
    //    //    {
    //    //       Mapper.MapperObject.Mapper.Map(userIban, input);
    //    //    }
    //    //    else
    //    //    {
    //    //        userIban = Mapper.MapperObject.Mapper.Map<FundingIban>(input);
    //    //        await _unitOfWork.UserIban.AddAsync(userIban,token);
    //    //    }
    //    //    await _unitOfWork.CompleteAsync(token);

    //    //    output.IsSubmitted = true;
    //    //    return output;

    //    //}

    //    public async Task<VerifyOTPOutputDto> VerifyOtp(VerifyOTPInputDto input, int productTypeId, CancellationToken token)
    //    {
    //        var output = new VerifyOTPOutputDto();
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId,token);
    //        if (user == null)
    //            throw new AppException(ExceptionEnum.RecordNotExist);

    //        var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, productTypeId,token);
    //        if (fundingResponse == null)
    //            throw new AppException(ExceptionEnum.ItemNotFound);

    //        await _oTpService.VerifyUserOtp(input.ReferenceId, input.Otp,token);
    //        await _unitOfWorkAuth.CompleteAsync(token);
    //        await _unitOfWork.CompleteAsync(token);
    //        output.IsVerified = true;
    //        return output;
    //    }

    //    //public async Task<SubmitFundingOutput> SubmitFunding(SubmitFundingInputDto input, int productTypeId, CancellationToken token)
    //    //{
    //    //    var output = new SubmitFundingOutput();
    //    //    if (!input.Disclaimer)
    //    //        throw new AppException(ExceptionEnum.DisclaimerShouldBeChecked);

    //    //    User user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId,token);
    //    //    if (user == null)
    //    //        throw new AppException(ExceptionEnum.UserNotFound);

    //    //    await _oTpService.VerifyUserOtp(input.ReferenceId, null,token);
    //    //    await _unitOfWorkAuth.CompleteAsync(token);

    //    //    var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(input.ExternalId, productTypeId,token);
    //    //    if (inquiry == null)
    //    //        throw new AppException(ExceptionEnum.ItemNotFound);

    //    //    var provider = await _unitOfWork.Provider.GetById(input.ProviderId,token);
    //    //    if (provider == null)
    //    //        throw new AppException(ExceptionEnum.ProviderNotFound);

    //    //    var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, productTypeId,token);
    //    //    if (fundingResponse == null)
    //    //        throw new AppException(ExceptionEnum.ItemNotFound);
 

    //    //    var yakeenReqModl = YakeenInfoRequestModel.Create(
    //    //                 BirthDate: inquiry.ClientDateOfBirth,
    //    //                 ClientId: inquiry.ClientId,
    //    //                 Channel: GlobalInfo.Channel,
    //    //                 UserId: _globalInfo.UserId,
    //    //                 UserName: _globalInfo.UserName
    //    //             );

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
    //    //        record.SetCreationData(inquiry.ProductTypeId, _utilities.GetServerIp(), inquiry.UserId, inquiry.CreateUserName, fundingResponse.Id);

    //    //        await _unitOfWork.ApprovementQueue.AddAsync(record,token);
    //    //        await _unitOfWork.CompleteAsync(token);
    //    //    }
    //    //    var smsRes = SendSms(user.ClientId, user.Email, user.PhoneNumber, fundingResponse.QuotationNo, SMSMethodEnum.SubmitFunding,token);
    //    //    if (!smsRes)
    //    //        throw new AppException(ExceptionEnum.SendSmsFailed);

    //    //    SendEmailInput model = SendEmailInput.Create(fundingResponse.CreateDate.ToString(), MailMethodsEnum.SubmittedLoanRequest, provider.Key,
    //    //                                    fundingResponse.QuotationNo, user.Email,
    //    //                                    CREDIT.Infrastructure.Resources.ResourcesHepler.GetMessage(ProductTypeEnum.PropertyLoan.ToString()),
    //    //                                    user.Id, user.ClientId, (int)ProductTypeEnum.PropertyLoan);

    //    //    bool res = await _emailSender.SendMailAsync(model,token);
    //    //    if (!res)
    //    //        throw new AppException(ExceptionEnum.SendMailFailed);

    //    //    output.Success = true;
    //    //    return output;
    //    //}

    //    public async Task<List<GetActiveFundingRequestsOutputDto>> GetActiveFundingRequests(int productTypeId, CancellationToken token)
    //    {
    //        var output = new List<GetActiveFundingRequestsOutputDto>();
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId,token);
    //        if (user is null)
    //            throw new AppException(ExceptionEnum.UserNotFound);

    //        List<FundingResponse> activeFundingRequests = await _unitOfWork.FundingResponse.GetAllFundingByUserIdAsync(_globalInfo.UserId, productTypeId,token);
    //        return Mapper.MapperObject.Mapper.Map<List<GetActiveFundingRequestsOutputDto>>(activeFundingRequests);

    //    }
    //    public async Task<NotificationOutputDto> GetFundingByNotification(FundingResponseDto input, int productTypeId, CancellationToken token)
    //    {
    //        var output = new NotificationOutputDto();

    //        if (string.IsNullOrEmpty(input.ReferenceId))
    //            throw new AppException(ExceptionEnum.ReferenceIdNotValid);

    //        if (string.IsNullOrEmpty(input.QuotationNo))
    //            throw new AppException(ExceptionEnum.QuotationNoNotValid);

    //        if (input.QuotationExpiryDate == null)
    //            throw new AppException(ExceptionEnum.QuotationExpiryDateNotValid);

    //        if (input.LoanStartDate == null)
    //            throw new AppException(ExceptionEnum.LoanStartDateNotValid);

    //        if (input.LoanEndDate == null)
    //            throw new AppException(ExceptionEnum.LoanEndDateNotValid);

    //        var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, productTypeId,token);
    //        if (fundingResponse == null)
    //            throw new AppException(ExceptionEnum.ReferenceIdNotValid);

    //        User user = await _unitOfWork.User.GetFirstOrDefault(fundingResponse.CreateUser,token);
    //        if (user is null)
    //            throw new AppException(ExceptionEnum.UserNotFound);

    //        fundingResponse = Mapper.MapperObject.Mapper.Map<FundingResponse>(input);
    //        fundingResponse.CreateUser = user.Id;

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
    //                attach.AttachmentName = UploadfundingResponseFile(item,token);
    //                if (string.IsNullOrEmpty(attach.AttachmentName))
    //                {
    //                    throw new AppException(ExceptionEnum.FailedToSavefundingResponse);
    //                }
    //                fundingResponse.Attachmentfromfinanceprovider.Add(attach);
    //            }
    //        }
    //        //requested files to upload from client, but provider will send to naqdi files codes which provider needs.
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

    //        await _unitOfWork.FundingResponse.AddAsync(fundingResponse,token);
    //        await _unitOfWork.CompleteAsync(token);

    //        //output.Success = true;
    //        // will notify user in his profile.
    //        //await _notificationService.SentToUser("Got a new quotation click to view", user.Id, Notification_Type.QuotationNotification.GetHashCode());
    //        return output;
    //    }
    //    public async Task<UpdateInitialFundingOutputDto> UpdateInitialFundingRequest(UpdateInitialFundingInputDto input, int productTypeId, CancellationToken token)
    //    {
    //        var output = new UpdateInitialFundingOutputDto();
    //        var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(input.ExternalId, productTypeId,token);
    //        if (inquiry == null)
    //        {
    //            throw new AppException(ExceptionEnum.ExternalIdNotExist);
    //        }

    //        var initialFundingRequest = await _unitOfWork.InitialFundingRequest.GetFirstOrDefault(input.ExternalId, productTypeId,token);
    //        if (initialFundingRequest != null)
    //        {
    //            Mapper.MapperObject.Mapper.Map(input, initialFundingRequest);
    //        }

    //        Mapper.MapperObject.Mapper.Map(input, inquiry);
    //        _unitOfWork.CompleteAsync(token);

    //        output.Status = true;
    //        return output;
    //    }

    //    //public async Task<CheckoutFundingOutputDto> CheckoutFunding(CheckoutFundingInputDto input, int productTypeId, CancellationToken token)
    //    //{
    //    //    var output = new CheckoutFundingOutputDto();
    //    //    if (!input.Disclaimer)
    //    //        throw new AppException(ExceptionEnum.DisclaimerError);

    //    //    User user = await _unitOfWork.User.GetFirstOrDefault(input.ClientId,token);
    //    //    if (user is null)
    //    //        throw new AppException(ExceptionEnum.UserNotFound);

    //    //    var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(input.ExternalId, productTypeId,token);
    //    //    if (inquiry == null)
    //    //        throw new AppException(ExceptionEnum.ExternalIdNotExist);

    //    //    var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, productTypeId,token);
    //    //    if (fundingResponse == null)
    //    //        throw new AppException(ExceptionEnum.ExternalIdNotExist);

    //    //    var fundingRequest = _unitOfWork.FundingRequest.Find(x => x.Id == fundingResponse.FundingRequestId,token).FirstOrDefault();
    //    //    if (fundingRequest == null)
    //    //        throw new AppException(ExceptionEnum.ExternalIdNotExist);

        

    //    //    var yakeenReqModl = YakeenInfoRequestModel.Create(
    //    //                 BirthDate: inquiry.ClientDateOfBirth,
    //    //                 ClientId: inquiry.ClientId,
    //    //                 Channel: GlobalInfo.Channel,
    //    //                 UserId: _globalInfo.UserId,
    //    //                 UserName: _globalInfo.UserName
    //    //             );

    //    //    var yakeenUser = await _yakeenService.SaudiOrNonSaudiByNin(inquiry.ClientId, inquiry.ClientDateOfBirth,token);
    //    //    if (yakeenUser == null)
    //    //        throw new AppException(ExceptionEnum.UserNotFound);

    //    //    output = Mapper.MapperObject.Mapper.Map<CheckoutFundingOutputDto>(fundingResponse);

    //    //    var userIban = await _unitOfWork.UserIban.GetUserIban(input.ExternalId, fundingResponse.ProviderId,token);
    //    //    if (userIban != null)
    //    //    {
    //    //        output.Iban = userIban.Iban;
    //    //    }

    //    //    if (fundingRequest.AqarDetailId.HasValue)
    //    //    {

    //    //        var aqarDetails = _unitOfWork.AqarDetail.Find(x => x.Id == fundingRequest.AqarDetailId,token, null,
    //    //             "ContentsOFProperty,AdditionalInformation,FeaturesAndAmenities,FixturesandFittings,LocationandNearby"
    //    //            ).FirstOrDefault();

    //    //        output.AqarDetails = Mapper.MapperObject.Mapper.Map<AqarDetailsOutputDto>(aqarDetails);
    //    //    }
    //    //    else
    //    //    {
    //    //        var WatheqDetails = _unitOfWork.WatheqDetail.Find(x => x.SaqNo == inquiry.SAQNo,token, null,
    //    //             "DeedDetails,CourtDetails,DeedInfo,OwnerDetails,DeedLimitsDetails,RealEstateDetails"
    //    //            ).FirstOrDefault();
    //    //        output.WatheqDetails = new WatheqDetailsOutputDto
    //    //        {
    //    //            SaqNo = WatheqDetails.SaqNo,
    //    //            OwnerNationalId = WatheqDetails.OwnerNationalId,
    //    //            IdType = WatheqDetails.IdType,
    //    //            DeedStatus = WatheqDetails.DeedStatus,
    //    //            DeedNumber = WatheqDetails.DeedDetails.DeedNumber,
    //    //            DeedSerial = WatheqDetails.DeedDetails.DeedSerial,
    //    //            DeedDate = WatheqDetails.DeedDetails.DeedDate,
    //    //            DeedText = WatheqDetails.DeedDetails.DeedText,
    //    //            DeedSource = WatheqDetails.CourtDetails.DeedSource,
    //    //            DeedCity = WatheqDetails.CourtDetails.DeedCity,
    //    //            DeedArea = WatheqDetails.DeedInfo.DeedArea,
    //    //            DeedAreaText = WatheqDetails.DeedInfo.DeedAreaText,
    //    //            IsRealEstateConstrained = WatheqDetails.DeedInfo.IsRealEstateConstrained,
    //    //            IsRealEstateHalted = WatheqDetails.DeedInfo.IsRealEstateConstrained,
    //    //            IsRealEstateMortgaged = WatheqDetails.DeedInfo.IsRealEstateConstrained,
    //    //            IsRealEstateTestamented = WatheqDetails.DeedInfo.IsRealEstateConstrained
    //    //        };

    //    //    }
    //    //    output.FullName = yakeenUser.Result.personBasicInfo.firstNameT + " " + yakeenUser.Result.personBasicInfo.fatherNameT + " " + yakeenUser.Result.personBasicInfo.grandFatherNameT;
    //    //    output.Key = fundingResponse.ProviderName;
    //    //    return output;
    //    //}

    //    public UploadAccountStatementOutputDto UploadAccountStatement(IFormFile file, string referenceId, CancellationToken token)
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

    //        if (input.StatusCode == 1 && input.DeliverDate == null)
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="DeliverDate" ,
    //                    Message="DeliverDate is null" } };
    //            return output;
    //        }

    //        var loanRequest = await _unitOfWork.UserLoan.GetLoanByReferenceId(input.ReferenceId,token);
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

    //        loanRequest = Mapper.MapperObject.Mapper.Map<UserLoan>(input);
    //        loanRequest.IsAmountTransfered = true;

    //        await _unitOfWork.CompleteAsync(token);

    //        //await _notificationService.SentToUser("your loan request amount has been transfered to your bank account", loanRequest.CreateUser, Notification_Type.ProductDelivered.GetHashCode());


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

    //        var loanRequest = await _unitOfWork.UserLoan.GetLoanByReferenceId(input.ReferenceId,token);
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

    //        loanRequest.Commission = input.TransferCommission;
    //        loanRequest.CommissionTransferedDate = input.TransferDate;
    //        loanRequest.IsAmountTransfered = true;

    //        await _unitOfWork.CompleteAsync(token);


    //        output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Success;
    //        return output;
    //    }
    //    public async Task<CanGetFundingOutputDto> CanGetFunding(CanGetFundingInputDto input, CancellationToken token)
    //    {
    //        //todo: we should check HasActiveFundings
    //        var output = new CanGetFundingOutputDto();
    //        (bool hasActiveFundings, int remainingHours, string productName) ActiveProducts = await HasActiveFundings(input.ClientId, token);
    //        if (ActiveProducts.hasActiveFundings)
    //        {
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
    //                return output;
    //            }

    //            var activeFunding = await _unitOfWork.ApprovementQueue.GetQueueItemByExternalId(inquiry.ExternalId,token);
    //            if (activeFunding == null || (activeFunding.ErrorCode == (int)StatusCodeEnum.Failure)
    //                || activeFunding.CreateDate.AddHours(_settings.ExpirySettings.CanGetFunding) < DateTime.Now)
    //            {
    //                output.CanGetFunding = true;
    //                return output;
    //            }

    //            output.CanGetFunding = false;
    //            output.RemainingHoursToGetFunding = _settings.ExpirySettings.CanGetFunding - DateTime.Now.Subtract(activeFunding.CreateDate).Hours;
    //            return output;
    //        }
    //    }

    //    private async Task<(bool hasActiveFundings, int remainingHours, string product)> HasActiveFundings(string clientId, CancellationToken token)
    //    {
    //        bool hasActiveFundings = true;
    //        int remainingHours = default(int);
    //        string productName = string.Empty;

    //        var logs = await _unitOfWork.ApprovementQueue.GetActiveFundings(clientId, _settings.ExpirySettings.CanGetFunding , token);
    //        if (logs.Count == 0)
    //            hasActiveFundings = false;
    //        else
    //        {
    //            var firstLog = logs.First();
    //            remainingHours = _settings.ExpirySettings.CanGetFunding - DateTime.Now.Subtract((DateTime)logs.First().CreateDate).Hours;
    //            productName = GlobalInfo.Lang == "ar" ? firstLog.ProductType.NameAr.ToString() : firstLog.ProductType.NameEn.ToString();
    //        }

    //        (bool hasActiveFundings, int remainingHours, string product) val = (hasActiveFundings, remainingHours, productName);
    //        return val;
    //    }
    //    public async Task<UploadAttachmentOutputDto> UploadFundingFiles(List<UploadFundingAttachmentInputDto> input, int productTypeId, CancellationToken token)
    //    {
    //        var output = new UploadAttachmentOutputDto();


    //        foreach (var item in input)
    //        {
    //            var response = await _unitOfWork.FundingResponse.GetFunding(item.ReferenceId, productTypeId, token);

    //            var filename = item.FileName;
    //            if (_mediator.CopyFileToActualFolder(filename, _mediator.GetTempAttachmentPath(), _mediator.GetActualAttachmentPath()))
    //            {
    //                _mediator.DeleteFileFromTempFolder(filename);

    //                var attach = RequestedProviderAttachment.Create(item.ProviderId, item.AttachmentCode, _globalInfo.UserId,
    //                    null, null, item.ExternalId, item.ReferenceId);

    //                attach.ActualFileName = filename;
    //                attach.ActualPath = filename;
    //                attach.IsUploaed = true;
    //                attach.FundingResponseId = response.Id;
    //                attach.CreateUserName = _globalInfo.UserName;
    //                attach.CreateUser = _globalInfo.UserName;

    //                await _unitOfWork.RequestedProviderAttachment.AddAsync(attach, token);

    //                await _unitOfWork.CompleteAsync(token);
    //            }
    //        }

    //        output.Submitted = true;
    //        return output;
    //    }

    //    #endregion

    //    #region Helper Functions
    //    private string UploadfundingResponseFile(AttachmentDto item, CancellationToken token)
    //    {
    //        if (item.AttachmentFile == null && item.AttachmentFileName != null)
    //        {
    //            using (var webClient = new WebClient())
    //            {
    //                item.AttachmentFile = webClient.DownloadData(item.AttachmentFileName);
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
    //        _settings.ExpirySettings.OtpExpiryDateMinutes == 0 ? 5 : _settings.ExpirySettings.OtpExpiryDateMinutes,
    //        referenceId);
    //        var smsModel = SmsRequestDto.Create(
    //                     Email: email,
    //                     ProductType: ProductTypeEnum.PropertyLoan.GetHashCode(),
    //                     QuotationNo: "",
    //                     SystemUrl: _settings.SystemUrl.ProfileUrl,
    //                     PhoneNumber: phoneNumber,
    //                     MessageBody: otp,
    //                     SmsTemplate: "SMSSubmitLoanRequest",
    //                     Otp: otp,
    //                     Provider: provider,
    //                     Method: method.ToString(),
    //                     Module: ProductTypeEnum.PropertyLoan.ToString(),
    //                     Channel: "",
    //                     ReferenceId: clientId,
    //                     LinkToBeShortened: "",
    //                     Status: "",
    //                     BankName: ""); 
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


    //}
}