namespace CREDIT.PersonalLoan.Application.Services.UseCases
{
    //public class FundingRequestService : IFundingRequestService
    //{
    //    #region Probs and Contr
    //    private readonly IUnitOfWork _unitOfWork;
    //    private readonly IYakeenService _yakeenService;
    //    private readonly IDakhleeService _dakhleeService;
    //    private readonly AppSettingsConfiguration _settings;
    //    private readonly IUtilities _utilities;
    //    private readonly IFundingProviderFactory _fundingProviderFactory;
    //    
    //    private readonly ISmsNotification _smsProvider;
    //    private readonly IEmailNotification _emailSender;
    //    private readonly IMailCreator _mailCreator;
    //    private readonly IMediator _mediator;
    //    private readonly CREDIT.Auth.Core.UnitOfWork.IUnitOfWork _unitOfWorkAuth;
    //    private readonly IOtpService _oTpService;
    //    private readonly ISimahService _simahService; 
    //    private readonly GlobalInfo _globalInfo;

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
    //        IMediator mediator,
    //        CREDIT.Auth.Core.UnitOfWork.IUnitOfWork unitOfWorkAuth,
    //        IOtpService otpService,
    //        ISimahService simahService )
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
    //    //public async Task<GetFundingOutputDto> GetFunding(GetFundingInputDto input, int ProductTypeId, CancellationToken token)
    //    //{
    //    //    var output = new GetFundingOutputDto();

    //    //    User user = await _unitOfWork.User.GetFirstOrDefault(input.ClientId, token);
    //    //    if (user == null)
    //    //        throw new AppException(ExceptionEnum.UserNotFound);

    //    //    var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(input.ExternalId, input.ClientId, ProductTypeId, token);
    //    //    if (inquiry == null)
    //    //        throw new AppException(ExceptionEnum.InquiryNotFound);

    //    //    var provider = await _unitOfWork.Provider.GetById(input.ProviderId, token);
    //    //    if (provider == null)
    //    //        throw new AppException(ExceptionEnum.ProviderNotFound);

    //    //    var yakeenClientOutput = await _yakeenService.SaudiOrNonSaudiByNin(user.ClientId, inquiry.ClientDateOfBirth, token);
    //    //    if (yakeenClientOutput.ErrorCode != BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>.ErrorCodes.Success)
    //    //        throw new CREDIT.Auth.Core.Global.AppException(CREDIT.Auth.Core.Enum.ExceptionEnum.YakeenClientNotFound);

    //    //    BaseOutput<DakhleeClient> dakhleeoutput = await GetDakhleeData(inquiry, token);

    //    //    var fundingProvider = _fundingProviderFactory.Create(provider);
    //    //    if (fundingProvider == null)
    //    //        throw new AppException(ExceptionEnum.ProviderNotFound);

    //    //    FundingRequest fundingRequest = await SaveFundingRequestEntity(input, inquiry, ProductTypeId, token);

    //    //    string referenceId = _utilities.GetNewReferenceId();
    //    //    FundingRequestDto requestModel = await GenerateFundingRequestDto(user, inquiry, dakhleeoutput, referenceId, provider, token);

    //    //    FundingResponseDto result = fundingProvider.GetFunding(requestModel, user?.Id, GlobalInfo.Channel, input.ExternalId, ProductTypeEnum.PersonalLoan, token);
    //    //    if (result == null || result.StatusCode != StatusCodeEnum.Success)
    //    //    {
    //    //        output.StatusCode = StatusCodeEnum.Failure;
    //    //        return output;
    //    //    }

    //    //    FundingResponse fundingResponse = InitFundingResponseEntity(inquiry, provider, fundingRequest, referenceId, result, ProductTypeId);

    //    //    FillAttachmentfromfinanceprovider(result, fundingResponse, token);

    //    //    FillAttachmentToUploadByClient(result, fundingResponse);

    //    //    await SaveFundingResponse(fundingResponse, token);
    //    //    if (fundingResponse.Id < 1)
    //    //        throw new AppException(ExceptionEnum.FailedToSavefundingResponse);

    //    //    output = PrepareOutput(provider, referenceId, result);
    //    //    return output;
    //    //}

    //    //public async Task<byte[]> GeFundingFile(DownloadFundingDocumentInputDto input, int ProductTypeId, CancellationToken token)
    //    //{
    //    //    byte[] output;
    //    //    var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, ProductTypeId, token);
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

    //        var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, ProductTypeId, token);
    //        if (fundingResponse == null)
    //        {
    //            throw new AppException(ExceptionEnum.ItemNotFound);
    //        }

    //        var userIban = await _unitOfWork.UserIban.GetUserIban(input.ExternalId, fundingResponse.ProviderId, token);
    //        if (userIban == null)
    //        {
    //            throw new AppException(ExceptionEnum.IBANNotFound);
    //        }

    //        string otp = _utilities.GetOtpRandom().ToString();
    //        if (!await SendOtpSms(otp, user.ClientId, user.Email, user.PhoneNumber,
    //            _globalInfo.LangIsArabic() ? fundingResponse.Provider.NameAr : fundingResponse.Provider.NameEn,
    //            input.ReferenceId, SMSMethodEnum.SubmitFunding, token))
    //            throw new AppException(ExceptionEnum.SendSmsFailed);

    //        output.Success = true;
    //        output.Otp = otp;
    //        return output;

    //    }

    //    //public async Task<SubmitIBANOutputDto> SubmitIban(SubmitIBANInputDto input, int ProductTypeId, CancellationToken token)
    //    //{
    //    //    var output = new SubmitIBANOutputDto();
    //    //    var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
    //    //    if (user == null)
    //    //        throw new AppException(ExceptionEnum.RecordNotExist);

    //    //    var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, ProductTypeId, token);
    //    //    if (fundingResponse == null)
    //    //        throw new AppException(ExceptionEnum.ItemNotFound);

    //    //    var provider = await _unitOfWork.Provider.GetById(input.ProviderId, token);
    //    //    if (provider == null)
    //    //        throw new AppException(ExceptionEnum.ProviderNotFound);

    //    //    if (!_utilities.ValidateIban(input.Iban))
    //    //        throw new AppException(ExceptionEnum.IbanNotValid);

    //    //    var userIban = await _unitOfWork.UserIban.GetUserIban(input.ExternalId, provider.Id, token);
    //    //    if (userIban != null)
    //    //    {
    //    //        Mapper.MapperObject.Mapper.Map(userIban, input);
    //    //    }
    //    //    else
    //    //    {
    //    //        userIban = Mapper.MapperObject.Mapper.Map<FundingIban>(input);
    //    //        await _unitOfWork.UserIban.AddAsync(userIban, token);
    //    //    }
    //    //    await _unitOfWork.CompleteAsync(token);

    //    //    output.IsSubmitted = true;
    //    //    return output;

    //    //}

    //    public async Task<VerifyOTPOutputDto> VerifyOtp(VerifyOTPInputDto input, int ProductTypeId, CancellationToken token)
    //    {
    //        var output = new VerifyOTPOutputDto();
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
    //        if (user == null)
    //            throw new AppException(ExceptionEnum.RecordNotExist);

    //        var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, ProductTypeId, token);
    //        if (fundingResponse == null)
    //            throw new AppException(ExceptionEnum.ItemNotFound);

    //        await _oTpService.VerifyUserOtp(input.ReferenceId, input.Otp, token);
    //        await _unitOfWorkAuth.CompleteAsync(token);
    //        await _unitOfWork.CompleteAsync(token);
    //        output.IsVerified = true;
    //        return output;
    //    }
    //    //public async Task<SubmitFundingOutput> SubmitFunding(SubmitFundingInputDto input, int ProductTypeId, CancellationToken token)
    //    //{
    //    //    var output = new SubmitFundingOutput();
    //    //    if (!input.Disclaimer)
    //    //        throw new AppException(ExceptionEnum.DisclaimerShouldBeChecked);

    //    //    User user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
    //    //    if (user == null)
    //    //        throw new AppException(ExceptionEnum.UserNotFound);

    //    //    await _oTpService.VerifyUserOtp(input.ReferenceId, null, token);
    //    //    await _unitOfWorkAuth.CompleteAsync(token);

    //    //    var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(input.ExternalId, ProductTypeId, token);
    //    //    if (inquiry == null)
    //    //        throw new AppException(ExceptionEnum.ItemNotFound);

    //    //    var provider = await _unitOfWork.Provider.GetById(input.ProviderId, token);
    //    //    if (provider == null)
    //    //        throw new AppException(ExceptionEnum.ProviderNotFound);

    //    //    var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, ProductTypeId, token);
    //    //    if (fundingResponse == null)
    //    //        throw new AppException(ExceptionEnum.ItemNotFound);


    //    //    var yakeenReqModl = YakeenInfoRequestModel.Create(
    //    //                 BirthDate: inquiry.ClientDateOfBirth,
    //    //                 ClientId: inquiry.ClientId,
    //    //                 Channel: GlobalInfo.Channel,
    //    //                 UserId: _globalInfo.UserId,
    //    //                 UserName: _globalInfo.UserName
    //    //             );

    //    //    var yakeenClientOutput = await _yakeenService.SaudiOrNonSaudiByNin(user.ClientId, inquiry.ClientDateOfBirth, token);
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
    //    //        record = Mapper.MapperObject.Mapper.Map<ApprovementQueue>(fundingResponse);
    //    //        record.SetCreationData(ProductTypeId, _utilities.GetServerIp(), inquiry.UserId, inquiry.CreateUserName, fundingResponse.Id);

    //    //        await _unitOfWork.ApprovementQueue.AddAsync(record, token);
    //    //        await _unitOfWork.CompleteAsync(token);
    //    //    }
    //    //    string msg_ar = string.Format("عزيزي {0} لقد تم تقديم طلبكم للحصول على {1} {2} بنجاح في {3}  {4}  ", user.UserName, "قرض شخصى  ", fundingResponse.ReferenceId, DateTime.Now.DayOfWeek, DateTime.Now);
    //    //    string msg_en = string.Format("Dear {0} Your request for {1} No. {2} has been submitted on the date {3}  {4} . ", user.UserName, "Personal Loan", fundingResponse.ReferenceId, DateTime.Now.DayOfWeek, DateTime.Now);
    //    //    await _notificationService.SentToUser(msg_ar, msg_en, fundingResponse.CreateUser, Notification_Type.SubmissionNotification.GetHashCode(), token);

    //    //    var smsRes = await SendSmsAsync(user.ClientId, user.Email, user.PhoneNumber, fundingResponse.QuotationNo, SMSMethodEnum.SubmitFunding, token);
    //    //    if (!smsRes)
    //    //        throw new AppException(ExceptionEnum.SendSmsFailed);

    //    //    SendEmailInput model = SendEmailInput.Create(fundingResponse.CreateDate.ToString(), MailMethodsEnum.SubmittedLoanRequest, provider.Key,
    //    //                                    fundingResponse.QuotationNo, user.Email,
    //    //                                    CREDIT.Infrastructure.Resources.ResourcesHepler.GetMessage(ProductTypeEnum.PersonalLoan.ToString()),
    //    //                                    user.Id, user.ClientId, ProductTypeId);

    //    //    bool res = await _emailSender.SendMailAsync(model, token);
    //    //    if (!res)
    //    //        throw new AppException(ExceptionEnum.SendMailFailed);

    //    //    output.Success = true;
    //    //    return output;
    //    //}
    //    public async Task<List<GetActiveFundingRequestsOutputDto>> GetActiveFundingRequests(int ProductTypeId, CancellationToken token)
    //    {
    //        var output = new List<GetActiveFundingRequestsOutputDto>();
    //        var user = await _unitOfWork.User.GetByIdAsync(_globalInfo.UserId, token);
    //        if (user is null)
    //            throw new AppException(ExceptionEnum.UserNotFound);

    //        List<FundingResponse> activeFundingRequests = await _unitOfWork.FundingResponse.GetAllFundingByUserIdAsync(_globalInfo.UserId, ProductTypeId, token);
    //        return Mapper.MapperObject.Mapper.Map<List<GetActiveFundingRequestsOutputDto>>(activeFundingRequests);

    //    }
    //    public async Task<NotificationOutputDto> GetFundingByNotification(FundingResponseDto input, int ProductTypeId, CancellationToken token)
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

    //        var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, ProductTypeId, token);
    //        if (fundingResponse == null)
    //            throw new AppException(ExceptionEnum.ReferenceIdNotValid);

    //        User user = await _unitOfWork.User.GetFirstOrDefault(fundingResponse.CreateUser, token);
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
    //                attach.AttachmentName = UploadfundingResponseFile(item, token);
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

    //        await _unitOfWork.FundingResponse.AddAsync(fundingResponse, token);
    //        await _unitOfWork.CompleteAsync(token);

    //        //output.Success = true;
    //        // will notify user in his profile.
    //        string message_Ar = $"  عزيزي، لقد تلقيت عروض تمويلية جديدة لطلبك التمويل الشخصى رقم {fundingResponse.ReferenceId}، انقر هنا للأطلاع عليها. ";
    //        string message_en = $"Dear you have received new finance quotations for your Personal Loan #Request_number {fundingResponse.ReferenceId}, click here to see your quotations";
    //        await _mediator.Send(new SentToUserQuery(message_Ar, message_en, user.Id, Notification_Type.QuotationNotification.GetHashCode()), token);
    //        return output;
    //    }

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

    //    //    _unitOfWork.BeginTran();
    //    //    FundingRequest fundingRequest = await SaveFundingRequestEntity(input, inquiry, ProductTypeId, token);

    //    //    string referenceId = _utilities.GetNewReferenceId();
    //    //    InitialFundingRequestDto requestModel = Mapper.MapperObject.Mapper.Map<InitialFundingRequestDto>(inquiry);
    //    //    requestModel.ReferenceId = referenceId;

    //    //    await SaveInitilialFundingRequest(input, user, requestModel, inquiry, token);

    //    //    InitialFundingResponseDto result = fundingProvider.GetInitialFunding(requestModel, user?.Id, GlobalInfo.Channel, input.ExternalId, ProductTypeEnum.PersonalLoan, token);
    //    //    if (result == null || result.StatusCode != StatusCodeEnum.Success)
    //    //    {
    //    //        output.ReferenceId = referenceId;
    //    //        output.StatusCode = StatusCodeEnum.Failure;
    //    //        return output;
    //    //    }

    //    //    FundingResponse fundingResponse = InitFundingResponseEntity(input, provider, fundingRequest, referenceId, result, ProductTypeId);

    //    //    FillAttachmentfromfinanceprovider(result, fundingResponse, token);

    //    //    FillAttachmentToUploadByClient(provider, result, fundingResponse);

    //    //    await _unitOfWork.FundingResponse.AddAsync(fundingResponse, token);
    //    //    await _unitOfWork.CompleteAsync(token);

    //    //    output = PrepareOutput(inquiry, provider, referenceId, result);
    //    //    _unitOfWork.CommitTran();
    //    //    return output;
    //    //}

    //    public async Task<UpdateInitialFundingOutputDto> UpdateInitialFundingRequest(UpdateInitialFundingInputDto input, int ProductTypeId, CancellationToken token)
    //    {
    //        var output = new UpdateInitialFundingOutputDto();
    //        var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(input.ExternalId, ProductTypeId, token);
    //        if (inquiry == null)
    //        {
    //            throw new AppException(ExceptionEnum.ExternalIdNotExist);
    //        }

    //        var initialFundingRequest = await _unitOfWork.InitialFundingRequest.GetFirstOrDefault(input.ExternalId, ProductTypeId, token);
    //        if (initialFundingRequest != null)
    //        {
    //            Mapper.MapperObject.Mapper.Map(input, initialFundingRequest);
    //        }

    //        Mapper.MapperObject.Mapper.Map(input, inquiry);
    //        await _unitOfWork.CompleteAsync(token);

    //        output.Status = true;
    //        return output;
    //    }
    //    //public async Task<CheckoutFundingOutputDto> CheckoutFunding(CheckoutFundingInputDto input, int ProductTypeId, CancellationToken token)
    //    //{
    //    //    var output = new CheckoutFundingOutputDto();
    //    //    if (!input.Disclaimer)
    //    //        throw new AppException(ExceptionEnum.DisclaimerError);

    //    //    User user = await _unitOfWork.User.GetFirstOrDefault(input.ClientId, token);
    //    //    if (user is null)
    //    //        throw new AppException(ExceptionEnum.UserNotFound);

    //    //    var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(input.ExternalId, ProductTypeId, token);
    //    //    if (inquiry == null)
    //    //        throw new AppException(ExceptionEnum.ExternalIdNotExist);

    //    //    var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, ProductTypeId, token);
    //    //    if (fundingResponse == null)
    //    //        throw new AppException(ExceptionEnum.ExternalIdNotExist);




    //    //    var yakeenReqModl = YakeenInfoRequestModel.Create(
    //    //              BirthDate: inquiry.ClientDateOfBirth,
    //    //              ClientId: inquiry.ClientId,
    //    //              Channel: GlobalInfo.Channel,
    //    //              UserId: _globalInfo.UserId,
    //    //              UserName: _globalInfo.UserName
    //    //          );


    //    //    var yakeenUser = await _yakeenService.SaudiOrNonSaudiByNin(inquiry.ClientId, inquiry.ClientDateOfBirth, token);
    //    //    if (yakeenUser == null)
    //    //        throw new AppException(ExceptionEnum.UserNotFound);

    //    //    output = Mapper.MapperObject.Mapper.Map<CheckoutFundingOutputDto>(fundingResponse);

    //    //    var userIban = await _unitOfWork.UserIban.GetUserIban(input.ExternalId, fundingResponse.ProviderId, token);
    //    //    if (userIban != null)
    //    //    {
    //    //        output.Iban = userIban.Iban;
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

    //        var loanRequest = await _unitOfWork.UserLoan.GetLoanByReferenceId(input.ReferenceId, token);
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

    //        string message_ar = $"عزيزي، لقدتمت الموافقة  على طلبك للحصول على طلبك التمويل الشخصى من {loanRequest.ProviderName}. ";
    //        string message_en = $"Dear, Your finance request Personal Loan has been Accepted by {loanRequest.ProviderName}. ";


    //        await _mediator.Send(new SentToUserQuery(message_ar, message_en, loanRequest.CreateUser, Notification_Type.ProductDelivered.GetHashCode()), token);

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

    //        var loanRequest = await _unitOfWork.UserLoan.GetLoanByReferenceId(input.ReferenceId, token);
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
    //        var output = new CanGetFundingOutputDto();
    //        //Check if the user has Active Product
    //        (bool hasActiveFundings, int remainingHours, string productName) ActiveProducts = await HasActiveFundings(input.ClientId, token);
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

    //            var inquiry = await _unitOfWork.InquiryRequest.GetInquiryRequestByProductID(input.ProductId, input.ClientId, token);
    //            if (inquiry == null)
    //            {
    //                output.CanGetFunding = true;
    //                output.ResultCode = CanGetFundingEnum.Success;
    //                return output;
    //            }
    //            else
    //            {


    //                List<FundingResponse> fundingResponses = await _unitOfWork.FundingResponse.GetLastActiveQuotationsByInquiryId(inquiry.Id, token);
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
    //    public async Task<UploadAttachmentOutputDto> UploadFundingFiles(List<UploadFundingAttachmentInputDto> input, int ProductTypeId, CancellationToken token)
    //    {
    //        var output = new UploadAttachmentOutputDto();
    //        //var requestedAttachmentsByProvider = await _unitOfWork.RequestedProviderAttachment.GetAllRequestedFiles(input[0].ProviderId,input[0]?.ExternalId);
    //        //if (requestedAttachmentsByProvider == null)
    //        //    throw new AppException(ExceptionEnum.NoProviderRequestedFilesExisted);
    //        ////validate every uploaded file with every requested attachment from provider.
    //        //foreach (var item in input)
    //        //{
    //        //    if (requestedAttachmentsByProvider.First(x => x.AttachmentCode == item.AttachmentCode) == null)
    //        //    {
    //        //        throw new AppException(ExceptionEnum.NoProviderRequestedFilesExisted);
    //        //    }
    //        //}
    //        //foreach (var item in requestedAttachmentsByProvider)
    //        //{
    //        //    var filename = input.First(x => x.AttachmentCode == item.AttachmentCode).FileName;
    //        //    if (_mediator.CopyFileToActualFolder(filename, _mediator.GetTempAttachmentPath(),
    //        //        _mediator.GetActualAttachmentPath()))
    //        //    {
    //        //        _mediator.DeleteFileFromTempFolder(filename);
    //        //       await _unitOfWork.RequestedProviderAttachment.SetRequestedFileIsUploaded((int)item.Id);
    //        //       await _unitOfWork.CompleteAsync(token);
    //        //    }
    //        //}            

    //        foreach (var item in input)
    //        {
    //            var response = await _unitOfWork.FundingResponse.GetFunding(item.ReferenceId, ProductTypeId, token);

    //            var filename = item.FileName;
    //            if (_mediator.CopyFileToActualFolder(filename, _mediator.GetTempAttachmentPath(),
    //                _mediator.GetActualAttachmentPath()))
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

    //    private void FillAttachmentToUploadByClient(FundingResponseDto result, FundingResponse fundingResponse)
    //    {
    //        if (fundingResponse?.AttachmentToUploadByClient?.Count > 0)
    //        {
    //            fundingResponse.AttachmentToUploadByClient = new List<RequestedProviderAttachment>();
    //            foreach (var item in result.AttachmentToUploadByClient)
    //            {
    //                var attach = RequestedProviderAttachment.Create(Convert.ToInt32(fundingResponse.ProviderId), item.AttachmentCode.Value, _globalInfo.UserId,
    //                    item.AttachmentNameAr, item.AttachmentNameEn, fundingResponse?.ExternalId, fundingResponse?.ReferenceId);

    //                fundingResponse.AttachmentToUploadByClient.Add(attach);
    //            }
    //        }
    //    }
    //    private async Task<bool> SendOtpSms(string otp, string clientId, string email, string phoneNumber, string provider, string referenceId, SMSMethodEnum method, CancellationToken token)
    //    {
    //        UserOTP newOtp = UserOTP.CreateUserOTP(method.ToString(), clientId, phoneNumber, email, otp,
    //        _settings.ExpirySettings.OtpExpiryDateMinutes == 0 ? 5 : _settings.ExpirySettings.OtpExpiryDateMinutes,
    //        referenceId);

    //        var smsModel = SmsRequestDto.Create(
    //                    Email: email,
    //                    ProductType: (int)ProductTypeEnum.PersonalLoan,
    //                    QuotationNo: "",
    //                    SystemUrl: _settings.SystemUrl.ProfileUrl,
    //                    PhoneNumber: phoneNumber,
    //                    MessageBody: otp,
    //                    SmsTemplate: "SMSSubmitLoanRequest",
    //                    Otp: otp,
    //                    Provider: "",
    //                    Method: method.ToString(),
    //                    Module: ProductTypeEnum.PersonalLoan.ToString(),
    //                    Channel: "",
    //                    ReferenceId: clientId,
    //                    LinkToBeShortened: "",
    //                    Status: "",
    //                    BankName: ""); 
    //        var smsOutput = await _smsProvider.SendSmsAsync(smsModel , token);
    //        if (smsOutput)
    //        {
    //            await _unitOfWorkAuth.UserOTP.AddAsync(newOtp , token);
    //            await _unitOfWorkAuth.CompleteAsync(token);
    //            return true;
    //        }
    //        return false;
    //    }
    //    private async Task<(bool hasActiveFundings, int remainingHours, string product)> HasActiveFundings(string clientId, CancellationToken token)
    //    {
    //        bool hasActiveFundings = true;
    //        int remainingHours = default(int);
    //        string productName = string.Empty;

    //        var logs = await _unitOfWork.ApprovementQueue.GetActiveFundings(clientId, _settings.ExpirySettings.CanGetFunding , token);

    //        //var logs = await _unitOfWork.ExecStoredProcedure("getActiveFundings"
    //        //            , new SqlParameter("@clientId", SqlDbType.NVarChar) { Value = clientId }
    //        //            , new SqlParameter("@canGetFundingPeriod", SqlDbType.Int) { Value = _settings.ExpirySettings.CanGetFunding }
    //        //            , new SqlParameter("@dbNames", SqlDbType.NVarChar) { Value = GetSourceDatabaseNames() }
    //        //);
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





    //    private static GetFundingOutputDto PrepareOutput(Provider provider, string referenceId, FundingResponseDto result)
    //    {
    //        GetFundingOutputDto output = Mapper.MapperObject.Mapper.Map<GetFundingOutputDto>(result);
    //        output.ReferenceId = referenceId;
    //        output.Key = provider.Key;
    //        return output;
    //    }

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

    //    #endregion
    //}
}