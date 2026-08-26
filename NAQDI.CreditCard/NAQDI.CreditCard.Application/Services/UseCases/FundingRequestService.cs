using MediatR;
using Microsoft.AspNetCore.Http;
using CREDIT.Application.DTO.Dto.Attachment.Input;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Application.DTO.Dto.Notification.Input;
using CREDIT.Application.DTO.Dto.Notification.Output;
using CREDIT.Application.DTO.Dto.Profile.Output;
using CREDIT.Auth.Application.Services;
using CREDIT.Auth.Application.Services.Ticket.Queries.SentToUser;
using CREDIT.Auth.Core.Entities.User;
using CREDIT.Core;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Dto.Integraion.SMS;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.Repositories.Base;
using CREDIT.Core.UnitOfWork;
using CREDIT.CreditCard.Application.Services.UseCases;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core.Dto.BlackList;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Enum;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;
using IEmailNotification = CREDIT.Core.Notifications.IEmailNotification;
using ISmsNotification = CREDIT.Core.Notifications.ISmsNotification;
using IUtilities = CREDIT.Core.Helpers.IUtilities;
using Notification_Type = CREDIT.Core.Enum.Notification_Type;

namespace CREDIT.Application.Services.UseCases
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
    //    private readonly CreditCard.Application.Services.UseCases.IFileService _mediator;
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
    //        CreditCard.Application.Services.UseCases.IFileService fileService,
    //        ISmsNotification smsProvider,
    //        IEmailNotification emailSender,
    //        IMediator mediator,
    //         CREDIT.Auth.Core.UnitOfWork.IUnitOfWork unitOfWorkAuth,
    //         IOtpService otpService,
    //         ISimahService simahService 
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
    //        _simahService = simahService;
    //    }
    //    #endregion

    //    #region Methods

    //    //public async Task<GetFundingOutputDto> GetFunding(GetFundingInputDto input, int productId, CancellationToken token)
    //    //{
    //    //    var output = new GetFundingOutputDto();
    //    //    User user = await _unitOfWork.User.GetFirstOrDefault(input.ClientId, token);
    //    //    if (user is null)
    //    //        throw new AppException(ExceptionEnum.UserNotFound);

    //    //    var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(input.ExternalId, input.ClientId , productId , token);
    //    //    if (inquiry == null)
    //    //        throw new AppException(ExceptionEnum.InquiryNotFound);

    //    //    var provider = await _unitOfWork.Provider.GetById(input.ProviderId, token);
    //    //    if (provider == null)
    //    //        throw new AppException(ExceptionEnum.ProviderNotFound);

    //    //    var fundingProvider = _fundingProviderFactory.Create(provider);
    //    //    if (fundingProvider == null)
    //    //        throw new AppException(ExceptionEnum.ProviderNotFound);

    //    //    FundingRequest fundingRequest = await SaveFundingRequest(input, inquiry , productId , token);

    //    //    string referenceId;
    //    //    FundingRequestDto requestModel;
    //    //    FillFundingRequestDto(inquiry, out referenceId, out requestModel);

    //    //    await GetDakhleeDetails(user, inquiry, requestModel, token);

    //    //    await GetSimahDetails(user, inquiry, requestModel, token);

    //    //    await FillFundingRequestAttachments(inquiry, provider, requestModel, token);

    //    //    FundingResponseDto result = fundingProvider.GetFunding(requestModel, user?.Id, GlobalInfo.Channel, input.ExternalId , ProductTypeEnum.CreditCard, token);
    //    //    if (result == null || result.StatusCode != StatusCodeEnum.Success)
    //    //    {
    //    //        output.StatusCode = StatusCodeEnum.Failure;
    //    //        return output;
    //    //    }

    //    //    FundingResponse fundingResponse = await CreateFundingResponse(provider, fundingRequest, referenceId, result, token);

    //    //    return await PrepareOutput(provider, referenceId, fundingResponse, token);
    //    //}

    //    //public async Task<byte[]> GeFundingFile(DownloadFundingDocumentInputDto input , int productId , CancellationToken token)
    //    //{
    //    //    byte[] output;
    //    //    var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId , productId, token);
    //    //    if (fundingResponse == null)
    //    //    {
    //    //        throw new AppException(ExceptionEnum.ItemNotFound);
    //    //    }

    //    //    var attachment = await _unitOfWork.FundingResponseAttachment.GetFirstOrDefault(fundingResponse.Id, input.AttachmentCode , token);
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
    //    public async Task<SendOTPOutputDto> SendOtp(SendOtpInputDto input , int productId , CancellationToken token)
    //    {
    //        var output = new SendOTPOutputDto();
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
    //        if (user == null)
    //            throw new AppException(ExceptionEnum.RecordNotExist);

    //        var clientStatus = await _mediator.Send(new  GetClientStatusQuery(user.ClientId, GlobalInfo.Channel, GlobalInfo.Lang) , token);
    //        if (clientStatus.ErrorCode == BaseOutput<GetClientStatusOutput>.ErrorCodes.Success)
    //        {
    //            if (clientStatus.Result.Blocked)
    //            {
    //                throw new AppException(ExceptionEnum.UserBlackListed);
    //            }
    //        }

    //        var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, productId , token);
    //        if (fundingResponse == null)
    //        {
    //            throw new AppException(ExceptionEnum.ItemNotFound);
    //        }

    //        string otp = _utilities.GetOtpRandom().ToString();
    //        if (!await SendOtpSms(otp, user.ClientId, user.Email, user.PhoneNumber,
    //            _globalInfo.LangIsArabic() ? fundingResponse.Provider.NameAr : fundingResponse.Provider.NameEn, 
    //            input.ReferenceId, SMSMethodEnum.SubmitFunding, token) )
    //            throw new AppException(ExceptionEnum.SendSmsFailed);

    //        output.Success = true;
    //        output.Otp = otp;
    //        return output;

    //    }
    //    public async Task<VerifyOTPOutputDto> VerifyOtp(VerifyOTPInputDto input, int productId, CancellationToken token)
    //    {
    //        var output = new VerifyOTPOutputDto();
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId , token);
    //        if (user == null)
    //            throw new AppException(ExceptionEnum.RecordNotExist);

    //        var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId , productId, token);
    //        if (fundingResponse == null)
    //            throw new AppException(ExceptionEnum.ItemNotFound);

    //        await _oTpService.VerifyUserOtp(input.ReferenceId, input.Otp , token);
    //        await _unitOfWorkAuth.CompleteAsync(token);
    //        await _unitOfWork.CompleteAsync(token);
    //        output.IsVerified = true;
    //        return output;
    //    }

    //    //public async Task<SubmitFundingOutput> SubmitFunding(SubmitFundingInputDto input, int productId, CancellationToken token)
    //    //{
    //    //    var output = new SubmitFundingOutput();
    //    //    if (!input.Disclaimer)
    //    //        throw new AppException(ExceptionEnum.DisclaimerShouldBeChecked);

    //    //    User user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
    //    //    if (user == null)
    //    //        throw new AppException(ExceptionEnum.UserNotFound);

    //    //    await _oTpService.VerifyUserOtp(input.ReferenceId, null , token);
    //    //    await _unitOfWorkAuth.CompleteAsync(token);

    //    //    var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(input.ExternalId, productId, token);
    //    //    if (inquiry == null)
    //    //        throw new AppException(ExceptionEnum.ItemNotFound);

    //    //    var provider = await _unitOfWork.Provider.GetById(input.ProviderId, token);
    //    //    if (provider == null)
    //    //        throw new AppException(ExceptionEnum.ProviderNotFound);

    //    //    var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId , productId, token);
    //    //    if (fundingResponse == null)
    //    //        throw new AppException(ExceptionEnum.ItemNotFound);

            
    //    //    var yakeenReqModl = YakeenInfoRequestModel.Create(
    //    //                     BirthDate: inquiry.ClientDateOfBirth,
    //    //                     ClientId: inquiry.ClientId,
    //    //                     Channel: GlobalInfo.Channel,
    //    //                     UserId: _globalInfo.UserId,
    //    //                     UserName: _globalInfo.UserName
    //    //                 ); 

    //    //    var yakeenClientOutput = await _yakeenService.SaudiOrNonSaudiByNin(user.ClientId, inquiry.ClientDateOfBirth , token);
    //    //    if (yakeenClientOutput.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
    //    //        throw new CREDIT.Auth.Core.Global.AppException(CREDIT.Auth.Core.Enum.ExceptionEnum.YakeenClientNotFound);

    //    //    var yakeenAddressOutput = await _yakeenService.SaudiOrNonSaudiAddressByNin(user.ClientId, inquiry.ClientDateOfBirth, token);
    //    //    if (yakeenAddressOutput.ErrorCode != BaseOutput<PersonNationalAddressInfoOutPutDTO>.ErrorCodes.Success)
    //    //        throw new CREDIT.Auth.Core.Global.AppException(CREDIT.Auth.Core.Enum.ExceptionEnum.YakeenAddressNotFound);

    //    //    var reqModel = new DakhleeInfoRequestModel
    //    //    {
    //    //        ClientId = _globalInfo.ClientId,
    //    //        DakhleeDataNumberOfDaysToInvalidate = _settings.IntegrationSettings.ElmDataThresholdNumberOfDaysToInvalidate
    //    //    };
    //    //    var dakhleeOutput = await _dakhleeService.GetClientDakhleeData(reqModel, token);
    //    //    if (dakhleeOutput.ErrorCode != BaseOutput<DakhleeResponseModel>.ErrorCodes.Success)
    //    //        throw new AppException(ExceptionEnum.ElmClientNotFound);


    //    //    ApprovementQueue record = await _unitOfWork.ApprovementQueue.GetFirstOrDefault(input.ReferenceId, token);
    //    //    if (record != null)
    //    //    {
    //    //        throw new AppException(ExceptionEnum.ItemAlreadyExist);
    //    //    }
    //    //    else
    //    //    {
    //    //        record = CREDIT.CreditCard.Application.Mapper.MapperObject.Mapper.Map<ApprovementQueue>(fundingResponse);
    //    //        record.SetCreationData(inquiry.ProductTypeId, _utilities.GetServerIp(), inquiry.UserId, inquiry.CreateUserName, fundingResponse.Id);                

    //    //        await _unitOfWork.ApprovementQueue.AddAsync(record, token);
    //    //        await _unitOfWork.CompleteAsync(token);
    //    //    }

    //    //    string msg_ar = string.Format("عزيزي {0} لقد تم تقديم طلبكم للحصول على {1} {2} بنجاح في {3}  {4}  ", user.UserName, "بطاقة ائتمانية", fundingResponse.ReferenceId, DateTime.Now.DayOfWeek, DateTime.Now);
    //    //    string msg_en = string.Format("Dear {0} Your request for {1} No. {2} has been submitted on the date {3}  {4} . ", user.UserName, "Credit Card", fundingResponse.ReferenceId, DateTime.Now.DayOfWeek, DateTime.Now);
    //    //    await _notificationService.SentToUser(msg_ar, msg_en, fundingResponse.CreateUser, Notification_Type.SubmissionNotification.GetHashCode(), token);

    //    //    var smsRes = SendSms(user.ClientId, user.Email, user.PhoneNumber, fundingResponse.QuotationNo, SMSMethodEnum.SubmitFunding, token);
    //    //    if (!smsRes)
    //    //        throw new AppException(ExceptionEnum.SendSmsFailed);


    //    //    SendEmailInput model = SendEmailInput.Create(fundingResponse.CreateDate.ToString(), MailMethodsEnum.SubmittedLoanRequest, provider.Key,
    //    //        fundingResponse.QuotationNo, user.Email,
    //    //        CREDIT.Infrastructure.Resources.ResourcesHepler.GetMessage(ProductTypeEnum.CreditCard.ToString()),
    //    //        user.Id, user.ClientId, (int)ProductTypeEnum.CreditCard);
            
    //    //    bool res = await _emailSender.SendMailAsync(model, token);
    //    //    if (!res)
    //    //        throw new AppException(ExceptionEnum.SendMailFailed);

    //    //    output.Success = true;
    //    //    return output;
    //    //}

    //    public async Task<List<GetActiveFundingRequestsOutputDto>> GetActiveFundingRequests(int productId , CancellationToken token)
    //    {
    //        var output = new List<GetActiveFundingRequestsOutputDto>();
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
    //        if (user is null)
    //            throw new AppException(ExceptionEnum.UserNotFound);

    //        List<FundingResponse> activeFundingRequests = await _unitOfWork.FundingResponse.GetAllFundingByUserIdAsync(_globalInfo.UserId, productId, token);
    //        return CREDIT.CreditCard.Application.Mapper.MapperObject.Mapper.Map<List<GetActiveFundingRequestsOutputDto>>(activeFundingRequests);

    //    }
    //    public async Task<NotificationOutputDto> GetFundingByNotification(FundingResponseDto input , int productId, CancellationToken token)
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

    //        if (string.IsNullOrEmpty(input.CreditCardName))
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="CreditCardName" ,
    //                    Message="CreditCardName is null" } };
    //            return output;
    //        }

    //        if (string.IsNullOrEmpty(input.CreditCardDescription))
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="CreditCardDescription" ,
    //                    Message="CreditCardDescription is null" } };
    //            return output;
    //        }

    //        if (string.IsNullOrEmpty(input.CreditCardFeatures))
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="CreditCardFeatures" ,
    //                    Message="CreditCardFeatures is null" } };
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

    //        if (input.StatusCode == StatusCodeEnum.Success && !input.CreditCardFees.Any())
    //        {
    //            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="CreditCardFees" ,
    //                    Message="CreditCardFees is null" } };
    //            return output;
    //        }

    //        var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, productId, token);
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

    //        CREDIT.CreditCard.Application.Mapper.MapperObject.Mapper.Map(input, fundingResponse);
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
    //        fundingResponse.CreditCardsProductTypeId = _unitOfWork.CreditCardsProduct.GetAllAsync(token).Result.FirstOrDefault(x => x.Code == input.CreditCardType).Id;
    //        int i = 0;
    //        var feesTypes = await _unitOfWork.FeesType.GetAllAsync(token);
    //        foreach (var item in input.CreditCardFees)
    //        {
    //            fundingResponse.CreditCardFees.ToList()[i].FeesTypeId = feesTypes.Where(f => f.Code == item.FeesCode).FirstOrDefault().Id;
    //            i++;
    //        }

    //        await _unitOfWork.CompleteAsync(token);

    //        string msg_ar = $"  عزيزي، لقد تلقيت عروض تمويلية جديدة لطلبك بطاقة ائتمان رقم {fundingResponse.ReferenceId}، انقر هنا للأطلاع عليها. ";
    //        string msg_en = $"Dear you have received new finance quotations for your Credit Card #Request_number {fundingResponse.ReferenceId}, click here to see your quotations";


    //        await _mediator.Send(new SentToUserQuery(msg_ar, msg_en, fundingResponse.CreateUser, Notification_Type.QuotationNotification.GetHashCode()), token);
    //        return output;
    //    }

    //    //public async Task<GetInitialFundingOutputDto> GetInitialFunding(GetInitialFundingInputDto input, int productId, CancellationToken token)
    //    //{
    //    //    var output = new GetInitialFundingOutputDto();
    //    //    User user = await _unitOfWork.User.GetFirstOrDefault(input.ClientId, token);

    //    //    var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(input.ExternalId, input.ClientId , productId, token);
    //    //    if (inquiry == null)
    //    //        throw new AppException(ExceptionEnum.InquiryNotFound);

    //    //    var provider = await _unitOfWork.Provider.GetById(input.ProviderId.Value, token);
    //    //    if (provider == null)
    //    //        throw new AppException(ExceptionEnum.ProviderNotFound);

    //    //    var fundingProvider = _fundingProviderFactory.Create(provider);
    //    //    if (fundingProvider == null)
    //    //        throw new AppException(ExceptionEnum.ProviderNotFound);

    //    //    _unitOfWork.BeginTran();
    //    //    FundingRequest fundingRequest = await SaveFundingRequest(input, inquiry , productId, token);

    //    //    string referenceId = _utilities.GetNewReferenceId();
    //    //    InitialFundingRequestDto requestModel = await FillInitialFundingRequestDto(input, user, inquiry, referenceId, token);

    //    //    InitialFundingResponseDto result = fundingProvider.GetInitialFunding(requestModel, user?.Id, GlobalInfo.Channel, input.ExternalId,   ProductTypeEnum.CreditCard, token);
    //    //    if (result == null || result.StatusCode != StatusCodeEnum.Success)
    //    //    {
    //    //        output.StatusCode = StatusCodeEnum.Failure;
    //    //        return output;
    //    //    }
    //    //    FundingResponse fundingResponse = await SaveFundingResponse(input, provider, fundingRequest, referenceId, result,token);

    //    //    return await PrepareInitialOutput(provider, referenceId, fundingResponse , token);
    //    //}

    //    public async Task<UpdateInitialFundingOutputDto> UpdateInitialFundingRequest(UpdateInitialFundingInputDto input, int productId, CancellationToken token)
    //    {
    //        var output = new UpdateInitialFundingOutputDto();
    //        var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(input.ExternalId , productId, token);
    //        if (inquiry == null)
    //        {
    //            throw new AppException(ExceptionEnum.ExternalIdNotExist);
    //        }

    //        var initialFundingRequest = await _unitOfWork.InitialFundingRequest.GetFirstOrDefault(input.ExternalId, productId, token);
    //        if (initialFundingRequest != null)
    //        {
    //            CREDIT.CreditCard.Application.Mapper.MapperObject.Mapper.Map(input, initialFundingRequest);
    //        }

    //        CREDIT.CreditCard.Application.Mapper.MapperObject.Mapper.Map(input, inquiry);
    //        _unitOfWork.CompleteAsync(token);

    //        output.Status = true;
    //        return output;
    //    }

    //    //public async Task<CheckoutFundingOutputDto> CheckoutFunding(CheckoutFundingInputDto input, int productId, CancellationToken token)
    //    //{
    //    //    var output = new CheckoutFundingOutputDto();
    //    //    if (!input.Disclaimer)
    //    //        throw new AppException(ExceptionEnum.DisclaimerError);

    //    //    User user = await _unitOfWork.User.GetFirstOrDefault(input.ClientId, token);
    //    //    if (user is null)
    //    //        throw new AppException(ExceptionEnum.UserNotFound);

    //    //    var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(input.ExternalId, productId, token);
    //    //    if (inquiry == null)
    //    //        throw new AppException(ExceptionEnum.ExternalIdNotExist);

    //    //    var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, input.ExternalId, productId, token);
    //    //    if (fundingResponse == null)
    //    //        throw new AppException(ExceptionEnum.ExternalIdNotExist);


    //    //    var yakeenReqModl = YakeenInfoRequestModel.Create(
    //    //                     BirthDate: inquiry.ClientDateOfBirth,
    //    //                     ClientId: inquiry.ClientId,
    //    //                     Channel: GlobalInfo.Channel,
    //    //                     UserId: _globalInfo.UserId,
    //    //                     UserName: _globalInfo.UserName
    //    //                 ); 

    //    //    var yakeenUser = await _yakeenService.SaudiOrNonSaudiByNin(inquiry.ClientId, inquiry.ClientDateOfBirth, token);
    //    //    if (yakeenUser == null)
    //    //        throw new AppException(ExceptionEnum.UserNotFound);

    //    //    output = CREDIT.CreditCard.Application.Mapper.MapperObject.Mapper.Map<CheckoutFundingOutputDto>(fundingResponse);
    //    //    output.CreditCardsProductTypeId = inquiry.CreditCardsProductTypeId;

    //    //    output.FullName = yakeenUser.Result.personBasicInfo.firstNameT + " " + yakeenUser.Result.personBasicInfo.fatherNameT + " " + yakeenUser.Result.personBasicInfo.grandFatherNameT;
    //    //    output.Logo = fundingResponse.ProviderName;

    //    //    var fees = await _unitOfWork.FeesType.GetAllAsync(token);
    //    //    output.CreditCardFees = output.CreditCardFees.Select(f =>
    //    //    {
    //    //        f.FeesNameAr = fees.FirstOrDefault(x => x.Id == f.FeesTypeId).NameAr;
    //    //        f.FeesNameEn = fees.FirstOrDefault(x => x.Id == f.FeesTypeId).NameEn;
    //    //        return f;
    //    //    }).ToList();

    //    //    return output;
    //    //}

    //    public UploadAccountStatementOutputDto UploadAccountStatement(IFormFile file, string referenceId , CancellationToken token)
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

    //        var product = await _unitOfWork.UserCreditCard.GetCreditCardByReferenceId(input.ReferenceId,token);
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

    //        CREDIT.CreditCard.Application.Mapper.MapperObject.Mapper.Map(input, product);

    //        await _unitOfWork.CompleteAsync(token);

    //        string msg_ar = $"عزيزي، لقدتمت الموافقة  على طلبك للحصول على طلبك بطاقة ائتمان من {product.ProviderName}. ";
    //        string msg_en = $"Dear, Your finance request Credit Card has been Accepted by {product.ProviderName}. ";

    //        await _mediator.Send(new SentToUserQuery(msg_ar, msg_en, product.CreateUser, Notification_Type.ProductDelivered.GetHashCode()), token);

    //        output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Success;
    //        return output;
    //    }
    //    public async Task<NotificationOutputDto> CommissionTransferNotification(CommissionTransferNotificationInputDto input,CancellationToken token)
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

    //        var loanRequest = await _unitOfWork.UserCreditCard.GetCreditCardByReferenceId(input.ReferenceId , token);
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
    //        //Check if the user has Active Product
    //        (bool hasActiveFundings, int remainingHours, string productName) ActiveProducts = await HasActiveFundings(input.ClientId , token);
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

    //            var inquiry = await _unitOfWork.InquiryRequest.GetInquiryRequestByProductID(input.ProductId, input.ClientId ,token);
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
    //                    output.ActiveQuotations = CREDIT.CreditCard.Application.Mapper.MapperObject.Mapper.Map<List<CheckoutFundingOutputDto>>(fundingResponses);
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


    //    public async Task<UploadAttachmentOutputDto> UploadFundingFiles(List<UploadFundingAttachmentInputDto> input , CancellationToken token)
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
    //                throw new AppException(ExceptionEnum.NoProviderRequestedFilesExisted);
    //            }
    //        }
    //        foreach (var item in requestedAttachmentsByProvider)
    //        {
    //            var filename = input.First(x => x.AttachmentCode == item.AttachmentCode).FileName;
    //            if (_mediator.CopyFileToActualFolder(filename, _mediator.GetTempAttachmentPath(),
    //                _mediator.GetActualAttachmentPath()))
    //            {
    //                _mediator.DeleteFileFromTempFolder(filename);
    //                await _unitOfWork.RequestedProviderAttachment.SetRequestedFileIsUploaded((int)item.Id , token);
    //                await _unitOfWork.CompleteAsync(token);
    //            }
    //        }
    //        output.Submitted = true;
    //        return output;
    //    }
    //    #endregion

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
    //            _settings.ExpirySettings.OtpExpiryDateMinutes == 0 ? 5 : _settings.ExpirySettings.OtpExpiryDateMinutes,
    //            referenceId);
    //        var smsModel = SmsRequestDto.Create(
    //                       Email: email,
    //                       ProductType: ProductTypeEnum.CreditCard.GetHashCode(),
    //                       QuotationNo: "",
    //                       SystemUrl: "",
    //                       PhoneNumber: phoneNumber,
    //                       MessageBody: otp,
    //                       SmsTemplate: "SMSSubmitLoanRequest",
    //                       Otp: otp,
    //                       Provider: provider,
    //                       Method: method.ToString(),
    //                       Module: ProductTypeEnum.CreditCard.ToString(),
    //                       Channel: "",
    //                       ReferenceId: clientId,
    //                       LinkToBeShortened: "",
    //                       Status: "",
    //                       BankName: provider);        
    //        var smsOutput = _smsProvider.SendSmsAsync(smsModel , token).Result;
    //        if (smsOutput)
    //        {
    //            await _unitOfWorkAuth.UserOTP.AddAsync(newOtp, token);
    //            await _unitOfWorkAuth.CompleteAsync(token);
    //            return true;
    //        }
    //        return false;
    //    }
    //    private async Task<(bool hasActiveFundings, int remainingHours, string product)> HasActiveFundings(string clientId , CancellationToken token)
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
        
     
    //    #endregion
    //}
}