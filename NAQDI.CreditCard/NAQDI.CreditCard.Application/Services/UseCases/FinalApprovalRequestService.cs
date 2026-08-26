 
using CREDIT.Core;
using CREDIT.Core.Dto.Integraion.Approval;
using CREDIT.Core.Dto.Integraion.SMS;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Inegration.Funding;
using CREDIT.CreditCard.Application.Services.UseCases;
using CREDIT.Core.UnitOfWork;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Helpers;
using IUtilities = CREDIT.Core.Helpers.IUtilities;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;
using CREDIT.Core.Entities.Funding;
using System.Collections.Generic;
using System.Linq;
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Infrastructure.Resources;
using CREDIT.Core.Dto.Notification.Output;
using CREDIT.Core.Dto.Integraion.Funding;
using System.Net;
using CREDIT.Core.Entities.Logs.Logging;
using System.IO;
using System.Net.Http;
using System.Text;
using CREDIT.Core.Notifications;
using CREDIT.Core.Dto.Integraion.Email;
using CREDIT.Core.Entities.CREDIT.Approval.Credit;
using CREDIT.Core.Entities.Lookups;
using System.Threading;
using CREDIT.Application.DTO.Dto.Notification.Output;
using CREDIT.Application.DTO.Dto.Notification.Input;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using CREDIT.Integration.Core.Enum;

using IEmailNotification = CREDIT.Core.Notifications.IEmailNotification;
using ISmsNotification = CREDIT.Core.Notifications.ISmsNotification;
using static System.Net.WebRequestMethods;
using CREDIT.Core.Entities.Providers;
using static QRCoder.PayloadGenerator.ShadowSocksConfig;
using System.Reflection;
using System.Threading.Channels;

namespace CREDIT.CreditCard.Application.Services.UseCases
{

    //public class FinalApprovalRequestService : IFinalApprovalRequestService
    //{
    //    private readonly Auth.Core.UnitOfWork.IUnitOfWork _authUnitofwork;
    //    private readonly Integration.Core.UnitOfWork.IUnitOfWork _intgUnitofwork;
    //    private readonly GlobalInfo _globalInfo;
    //    private readonly AppSettingsConfiguration _settings;
    //    private readonly IUtilities _utilities;
    //    private readonly IFundingProviderFactory _fundingProviderFactory;
    //    private readonly ISmsNotification _smsProvider;
    //    private readonly IEmailNotification _emailSender;
    //    
    //    private readonly IYakeenService _yakeenService;
    //    private readonly CREDIT.Core.UnitOfWork.IUnitOfWork _unitOfWork;
    //    private readonly CREDIT.Core.UnitOfWork.IUnitOfWorkLog _unitOfWorkLog;

    //    public FinalApprovalRequestService(
    //         CREDIT.Core.UnitOfWork.IUnitOfWork unitOfWork,
    //         Integration.Core.UnitOfWork.IUnitOfWork intgUnitofwork,
    //         GlobalInfo globalInfo,
    //         AppSettingsConfiguration settings,
    //         IUtilities utilities,
    //         IFundingProviderFactory fundingProviderFactory,
    //         ISmsNotification smsProvider,
    //         IEmailNotification emailSender,
    //         IFileService fileService,
    //         IYakeenService yakeenService,
    //         Auth.Core.UnitOfWork.IUnitOfWork authUnitofwork,
    //         CREDIT.Core.UnitOfWork.IUnitOfWorkLog unitOfWorkLog)
    //    {
    //        this._unitOfWork = unitOfWork;
    //        this._unitOfWorkLog = unitOfWorkLog;
    //        _globalInfo = globalInfo;
    //        _settings = settings;
    //        _utilities = utilities;
    //        _fundingProviderFactory = fundingProviderFactory;
    //        _smsProvider = smsProvider;
    //        _emailSender = emailSender;
    //        
    //        _yakeenService = yakeenService;
    //        _authUnitofwork = authUnitofwork;
    //        _intgUnitofwork = intgUnitofwork;
    //    }

    //    public async Task SubmitFinalApprovalRequest(int productId, CancellationToken token)
    //    {
    //        Serilog.Log.Information("SubmitFinalApprovalRequest started");

    //        var queueItems = await _unitOfWork.ApprovementQueue.GetListOfQueueItemByProvider(productId, token);

    //        if (queueItems == null)
    //        {
    //            Serilog.Log.Information("SubmitFinalApprovalRequest queueItems == null");

    //            return;
    //        }
    //        foreach (var queueItem in queueItems)
    //        {
    //            try
    //            {
    //                var dateBefore = DateTime.Now;

    //                string referenceId = queueItem.ReferenceId;
    //                var FundingResponse = await _unitOfWork.FundingResponse.GetFunding(referenceId, productId, token);
    //                if (FundingResponse == null)
    //                {
    //                    Serilog.Log.Information("SubmitFinalApprovalRequest Funding Response not found");

    //                    queueItem.SetError("Funding Response not found");
    //                    await _unitOfWork.CompleteAsync(token);
    //                    return;
    //                }

    //                var provider = await _unitOfWork.Provider.GetById(FundingResponse.ProviderId, token);
    //                if (provider == null)
    //                {
    //                    Serilog.Log.Information("SubmitFinalApprovalRequest provider not found");

    //                    queueItem.SetError("provider not found");
    //                    await _unitOfWork.CompleteAsync(token);
    //                    return;
    //                }

    //                var user = await _unitOfWork.User.GetByIdAsync(queueItem.CreateUser, token);
    //                if (user == null)
    //                {
    //                    Serilog.Log.Information("SubmitFinalApprovalRequest user not found");

    //                    queueItem.SetError("user not found");
    //                    await _unitOfWork.CompleteAsync(token);
    //                    return;
    //                }

    //                var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(FundingResponse.ExternalId, productId, token);
    //                if (inquiry == null)
    //                {
    //                    Serilog.Log.Information("SubmitFinalApprovalRequest inquiry not found");

    //                    queueItem.SetError("inquiry not found");
    //                    await _unitOfWork.CompleteAsync(token);
    //                    return;
    //                }

    //                var fundingProvider = _fundingProviderFactory.Create(provider);
    //                if (fundingProvider == null)
    //                {
    //                    Serilog.Log.Information("SubmitFinalApprovalRequest funding provider not found");

    //                    queueItem.SetError("funding provider not found");
    //                    await _unitOfWork.CompleteAsync(token);
    //                    return;
    //                }

    //                FinalApprovalRequest approvalRequest = await _unitOfWork.FinalApprovalRequest.GetFirstOrDefault(FundingResponse.ReferenceId, productId, token);
    //                if (approvalRequest == null)
    //                {
    //                    approvalRequest = Mapper.MapperObject.Mapper.Map<FinalApprovalRequest>(inquiry);

    //                    Mapper.MapperObject.Mapper.Map(provider, approvalRequest);
    //                    approvalRequest.ReferenceId = FundingResponse.ReferenceId;
    //                    approvalRequest.Id = 0;

    //                    await _unitOfWork.FinalApprovalRequest.AddAsync(approvalRequest, token);
    //                    await _unitOfWork.CompleteAsync(token);
    //                    Serilog.Log.Information("SubmitFinalApprovalRequest FinalApprovalRequest added");

    //                }
    //                var yakeenAddresssOutput = await _yakeenService.SaudiOrNonSaudiAddressByNin(user.ClientId, inquiry.ClientDateOfBirth, token);
    //                if (yakeenAddresssOutput.ErrorCode != BaseOutput<PersonNationalAddressInfoOutPutDTO>.ErrorCodes.Success)
    //                {
    //                    queueItem.SetError("National address not found");
    //                    await _authUnitofwork.Notification.AddAsync(new Auth.Core.Entities.Integeration.Notification.Notification()
    //                    {
    //                        InfoId = _globalInfo.UserId,
    //                        IsPendding = true,
    //                        Message_Ar = ResourcesHepler.GetTranslation("NationalAddressNotifyMessage").Replace("#NAME#", _globalInfo.UserName),
    //                        Message_En = ResourcesHepler.GetTranslation("NationalAddressNotifyMessage").Replace("#NAME#", _globalInfo.UserName),
    //                        UserId = _globalInfo.UserId
    //                    }, token);
    //                    await _authUnitofwork.CompleteAsync(token);
    //                    await _unitOfWork.CompleteAsync(token);
    //                    return;
    //                }
    //                user.YakeenAddressId = yakeenAddresssOutput?.Result?.personNationalAddressInfo?.Addresses[0]?.Id;
    //                var clientaddress = await _intgUnitofwork.YakeenAddress.GetByIdAsync(user.YakeenAddressId.Value, token);
    //                FinalApprovalRequestDto requestModel = new FinalApprovalRequestDto();

    //                Mapper.MapperObject.Mapper.Map(approvalRequest, requestModel, typeof(FinalApprovalRequest), typeof(FinalApprovalRequestDto));
    //                Mapper.MapperObject.Mapper.Map(clientaddress, requestModel, typeof(YakeenAddress), typeof(FinalApprovalRequestDto));

    //                queueItem.ServiceRequest = JsonConvert.SerializeObject(requestModel);
    //                //add requested attachments by client.
    //                var requiredToUploadAttachments = await _unitOfWork.RequestedProviderAttachment.GetAllRequestedFiles((int)provider.Id, inquiry.ExternalId, token);
    //                if (requiredToUploadAttachments?.Count > 0)
    //                {
    //                    requestModel.AttachmentToUploadByClients = new List<FundingRequestAttachment>();
    //                    requiredToUploadAttachments.ForEach(item =>
    //                    {
    //                        requestModel.AttachmentToUploadByClients.Add(
    //                            new FundingRequestAttachment(item.AttachmentCode, _mediator.GetFile(item.ActualPath), item.ActualFileName));
    //                    });
    //                }

    //                FinalApprovalResponseDto result = fundingProvider.GetFinalApprove(requestModel, user.Id, GlobalInfo.Channel, FundingResponse.ExternalId, ProductTypeEnum.CreditCard, token);
    //                queueItem.ServiceResponse = JsonConvert.SerializeObject(result);
    //                queueItem.ServiceResponseTimeInSeconds = DateTime.Now.Subtract(dateBefore).TotalSeconds;

    //                if (result == null || result.StatusCode != StatusCodeEnum.Success)
    //                {

    //                    queueItem.SetError("Failed To Send Final Approval");
    //                    await _unitOfWork.CompleteAsync(token);
    //                    return;
    //                }

    //                FinalApprovalResponse response = CREDIT.CreditCard.Application.Mapper.MapperObject.Mapper.Map<FinalApprovalResponse>(result);
    //                response.ReferenceId = referenceId;
    //                response.CreateUserName = _globalInfo.UserName;
    //                response.FinalApprovalRequestId = approvalRequest.Id;
    //                response.CreateDate = DateTime.Now;
    //                response.CreateUser = user.Id;
    //                response.CreateUserName = user.UserName;

    //                var feesTypes = await _unitOfWork.FeesType.GetAllAsync(token);
    //                int i = 0;
    //                foreach (var item in result?.CreditCardFees)
    //                {
    //                    response.CreditCardFees.ToList()[i].FeesTypeId = feesTypes.Where(f => f.Code == item.FeesCode).FirstOrDefault().Id;
    //                    i++;
    //                }
    //                string status = string.Empty;

    //                if (response.StatusCode == StatusCodeEnum.Success)
    //                {
    //                    UserCreditCard loan = Mapper.MapperObject.Mapper.Map<UserCreditCard>(FundingResponse);
    //                    loan.CreateDate = DateTime.Now;
    //                    loan.ProductTypeId = inquiry.ProductTypeId;
    //                    loan.ProviderId = provider.Id;
    //                    loan.ProviderName = provider.Key;
    //                    loan.UserId = user.Id;
    //                    loan.Id = 0;
    //                    _globalInfo.SetUserId(queueItem.CreateUser);
    //                    loan.IsContractSignedByNafith = _settings.Testing.Mode ? true : null;
    //                    var oldLoan = await _unitOfWork.UserCreditCard.GetCreditCardByReferenceId(queueItem.ReferenceId, token);
    //                    if ((oldLoan is null))
    //                    {
    //                        Serilog.Log.Information("SubmitFinalApprovalRequest user loan added");

    //                        await _unitOfWork.UserCreditCard.AddAsync(loan, token);// add onl if not exist.
    //                    }
    //                    else
    //                    {
    //                        Serilog.Log.Information("SubmitFinalApprovalRequest user loan updated");

    //                        await _unitOfWork.CompleteAsync(token);//update user loan only. 
    //                    }

    //                    queueItem.ErrorCode = (int)StatusCodeEnum.Success;
    //                    queueItem.SetError("Success");
    //                    await _unitOfWork.CompleteAsync(token);
    //                    status = "Accepted";
    //                }
    //                else if (response.StatusCode == StatusCodeEnum.Failure)
    //                {
    //                    queueItem.ErrorCode = (int)StatusCodeEnum.Failure;
    //                    queueItem.SetError("Failure");
    //                    status = "Rejected";
    //                    await _unitOfWork.CompleteAsync(token);
    //                }
    //                await _unitOfWork.FinalApprovalResponse.AddAsync(response, token);
    //                await _unitOfWork.CompleteAsync(token);
    //                Serilog.Log.Information("SubmitFinalApprovalRequest FinalApprovalResponse AddAsync");
    //                var smsModel = SmsRequestDto.Create(
    //                        Email: user.Email,
    //                        ProductType: ProductTypeEnum.CreditCard.GetHashCode(),
    //                        QuotationNo: FundingResponse.QuotationNo,
    //                        SystemUrl: _settings.SystemUrl.ProfileUrl,
    //                        PhoneNumber: user.PhoneNumber,
    //                        MessageBody: "",
    //                        SmsTemplate: "SMSLoanDone",
    //                        Otp: "",
    //                        Provider: provider.NameEn,
    //                        Method: SMSMethodEnum.LoanDone.ToString(),
    //                        Module: ProductTypeEnum.CreditCard.ToString(),
    //                        Channel: "",
    //                        ReferenceId: user.ClientId,
    //                        LinkToBeShortened: "",
    //                        Status: status,
    //                        BankName: provider.Key);                     
    //                var smsOutput = await _smsProvider.SendSmsAsync(smsModel, token);
    //                if (!smsOutput)
    //                {
    //                    queueItem.SetError("Failed to send sms");
    //                    queueItem.ErrorCode = 0;
    //                    await _unitOfWork.CompleteAsync(token);
    //                    return;
    //                }


    //                SendEmailInput model = SendEmailInput.Create(approvalRequest.CreateDate.ToString(), MailMethodsEnum.LoanDone, provider.Key,
    //                                        FundingResponse.QuotationNo, user.Email,
    //                                        ProductTypeEnum.CreditCard.ToString(),
    //                                        user.Id, user.ClientId, (int)ProductTypeEnum.CreditCard, Lang: "En", Status: status);

    //                bool emailRes = await _emailSender.SendMailAsync(model, token);
    //                if (!emailRes)
    //                {
    //                    queueItem.SetError("Failed to send sms");
    //                    queueItem.ErrorCode = 0;
    //                    await _unitOfWork.CompleteAsync(token);
    //                    return;
    //                }
    //            }
    //            catch (Exception ex)
    //            {
    //                Serilog.Log.Information(ex, "SubmitFinalApprovalRequest");

    //                queueItem.SetError(ex.ToString());
    //                queueItem.ErrorCode = 0;
    //                await _unitOfWork.CompleteAsync(token);
    //                Serilog.Log.Error(ex, ex.ToString());

    //                return;
    //            }
    //        }
    //    }

    //    //we add Signed Contracts By Nafith to user loan
    //    public async Task<NotificationOutputDto> AddSignedContractsByNafithNotification(SignNafithContractNotificationInPutDto input, int productId, CancellationToken token)
    //    {
    //        var log = PrividerNotificationLog.Create("AddSignedContractsByNafithNotification", _utilities.GetServerIp(), "Nafith", _utilities.GetUserAgent(),
    //            _utilities.GetUserIp(), JsonConvert.SerializeObject(input));

    //        NotificationOutputDto output = new NotificationOutputDto();
    //        try
    //        {
    //            if (input is null)
    //            {
    //                output.StatusCode = 0;
    //                output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="Request" ,
    //                    Message="Request is null" } };
    //                log.SetError(output.StatusCode.ToString(), JsonConvert.SerializeObject(output.Errors));
    //                await _unitOfWorkLog.PrividerNotificationLog.AddAsync(log, token);
    //                await _unitOfWorkLog.CompleteAsync(token);
    //                return output;
    //            }

    //            if (string.IsNullOrEmpty(input.ReferenceId))
    //            {
    //                output.StatusCode = 0;
    //                output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code =ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="ReferenceId" ,
    //                    Message="Reference Id is null" } };
    //                log.SetError(output.StatusCode.ToString(), JsonConvert.SerializeObject(output.Errors));
    //                await _unitOfWorkLog.PrividerNotificationLog.AddAsync(log, token);
    //                await _unitOfWorkLog.CompleteAsync(token);
    //                return output;
    //            }

    //            var userFunding = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId, productId, token);
    //            if (userFunding is null)
    //            {
    //                output.StatusCode = 0;
    //                output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="ReferenceId" ,
    //                    Message="Reference Id Not valid" } };
    //                log.SetError(output.StatusCode.ToString(), JsonConvert.SerializeObject(output.Errors));
    //                await _unitOfWorkLog.PrividerNotificationLog.AddAsync(log, token);
    //                await _unitOfWorkLog.CompleteAsync(token);
    //                return output;
    //            }

    //            var userApprovmentQueue = await _unitOfWork.ApprovementQueue.GetQueueItemByExternalId(userFunding.ExternalId, token);
    //            if (userApprovmentQueue is null)
    //            {
    //                output.StatusCode = 0;
    //                output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="ReferenceId" ,
    //                    Message="Reference Id Not Submitted" } };
    //                log.SetError(output.StatusCode.ToString(), JsonConvert.SerializeObject(output.Errors));
    //                await _unitOfWorkLog.PrividerNotificationLog.AddAsync(log, token);
    //                await _unitOfWorkLog.CompleteAsync(token);
    //                return output;
    //            }

    //            var product = await _unitOfWork.UserCreditCard.GetCreditCardByReferenceId(input.ReferenceId, token);
    //            if (product is null)
    //            {
    //                output.StatusCode = 0;
    //                output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="ReferenceId" ,
    //                    Message="User don't have product" } };
    //                log.SetError(output.StatusCode.ToString(), JsonConvert.SerializeObject(output.Errors));
    //                await _unitOfWorkLog.PrividerNotificationLog.AddAsync(log, token);
    //                await _unitOfWorkLog.CompleteAsync(token);
    //                return output;
    //            }


    //            product.IsContractSignedByNafith = input?.StatusCode == 1 ? true : false;
    //            if (product.IsContractSignedByNafith.HasValue && product.IsContractSignedByNafith.Value)
    //            {
    //                if (input?.Attachmentfromfinanceprovider?.Count > 0)
    //                {
    //                    product.SignedLoanContractAttachment = new List<SignedLoanContractAttachment>();

    //                    foreach (var item in input?.Attachmentfromfinanceprovider)
    //                    {
    //                        var attach = SignedLoanContractAttachment.Create(input.ReferenceId, input.StatusDescription, item.AttachmentCode,
    //                            product?.UserId, item.AttachmentNameAr, item.AttachmentNameEn);

    //                        attach.FileName = UploadfundingResponseFile(item);
    //                        if (string.IsNullOrEmpty(attach.FileName))
    //                        {
    //                            throw new AppException(ExceptionEnum.FailedToSavefundingResponse);
    //                        }
    //                        product.SignedLoanContractAttachment.Add(attach);
    //                        await _unitOfWork.SignedLoanContractAttachment.AddAsync(attach, token);
    //                    }
    //                }
    //            }


    //            //Add invoice here 
    //            Invoice oldInvoice = await _unitOfWork.Invoice.GetByRefIdAsync(userApprovmentQueue?.ReferenceId, token);
    //            if (oldInvoice == null)
    //            {
    //                var serialNo = _utilities.GetNewReferenceId();
    //                var url = string.Format("http://chart.apis.google.com/chart?cht=qr&chs={1}x{2}&chl={0}", serialNo, 100, 100);
    //                WebResponse response = default(WebResponse);
    //                Stream remoteStream = default(Stream);
    //                StreamReader readStream = default(StreamReader);
    //                WebRequest request = WebRequest.Create(url);
    //                response = request.GetResponse();
    //                remoteStream = response.GetResponseStream();
    //                readStream = new StreamReader(remoteStream);
    //                System.Drawing.Image img = System.Drawing.Image.FromStream(remoteStream);

    //                string QrCodePath = Path.Combine(_settings.AttachmentSettings.QrCode, "qrCode_" + serialNo + ".png");
    //                img.Save(QrCodePath);
    //                response.Close();
    //                remoteStream.Close();
    //                readStream.Close();

    //                var invoice = new Invoice
    //                {
    //                    CreateDate = DateTime.Now,
    //                    CreateUser = product.UserId,
    //                    CreateUserName = product?.UserName,
    //                    ExternalId = product?.ExternalId,
    //                    ProviderId = userApprovmentQueue.ProviderId,
    //                    ProviderName = userApprovmentQueue.ProviderName,
    //                    ReferenceId = userApprovmentQueue?.ReferenceId,
    //                    SerialNo = serialNo,
    //                    QRCode = QrCodePath
    //                };

    //                var user = await _unitOfWork.User.GetByIdAsync(userApprovmentQueue?.CreateUser, token);
    //                var provider = await _unitOfWork.Provider.GetById(userApprovmentQueue.ProviderId, token);


    //                GenerateInvoiceInputDto data = new GenerateInvoiceInputDto
    //                {
    //                    CreationDate = DateTime.Now,
    //                    ClientId = user.ClientId,
    //                    SerialNo = invoice.SerialNo,
    //                    ProductName = "Personal Loan",
    //                    ProviderNameAr = provider.NameAr,
    //                    ProviderNameEn = provider.NameEn,
    //                    LoanAmount = userFunding.CreditCardFees.FirstOrDefault(x => x.FeesTypeId == 1).FeesValue,
    //                    Address = provider.Address,
    //                    CrNumber = provider.CrNumber,
    //                    VatNumber = provider.VatNumber,
    //                    QRCode = QrCodePath
    //                };
    //                data.Fees = (data.LoanAmount * 15 / 100);
    //                data.TotalAmount = data.Fees + data.LoanAmount;

    //                var res = GenerateFileFromPolicyData(data, "NQDIInvoice", out string exp);
    //                string fileName = "invoice_" + invoice.SerialNo + ".pdf";
    //                string filePath = _settings.AttachmentSettings.Invoice;

    //                System.IO.File.WriteAllBytes(Path.Combine(filePath, fileName), res);

    //                invoice.InvoiceFile = new List<InvoiceFile>();
    //                invoice.InvoiceFile.Add(new InvoiceFile
    //                {
    //                    ServerIp = _utilities.GetServerIp(),
    //                    FilePath = filePath,
    //                    FileName = fileName,
    //                    CreateDate = DateTime.Now,
    //                    CreateUser = product?.UserId,
    //                    CreateUserName = product?.UserName
    //                });
    //                _unitOfWork.Invoice.AddAsync(invoice, token);
    //            }
    //            Agreement oldAgreement = await _unitOfWork.Agreement.GetByRefIdAsync(userApprovmentQueue?.ReferenceId, token);
    //            if (oldAgreement == null)
    //            {
    //                var agreement = Agreement.Create(product?.UserId, product?.UserName, product?.ExternalId, userApprovmentQueue.ProviderId,
    //                    userApprovmentQueue.ProviderName, userApprovmentQueue?.ReferenceId, _utilities.GetServerIp());

    //                var user = await _unitOfWork.User.GetByIdAsync(userApprovmentQueue?.CreateUser, token);
    //                var client = await _intgUnitofwork.YakeenClient.GetYakeenClient(user.ClientId, token);
    //                var address = await _intgUnitofwork.YakeenAddress.GetYakeenAddress(user.ClientId, token);
    //                var nationality = await _unitOfWork.Nationality.GetByCode(client.NationalityCode, token);

    //                var provider = await _unitOfWork.Provider.GetById(userApprovmentQueue.ProviderId, token);
    //                var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(userFunding.ExternalId, productId, token);
    //                var data = new GenerateAgreementInputDto
    //                {
    //                    CreatedDate = DateTime.Now,
    //                    ClientName = (client.FirstNameAr + " " + client.MiddelNameAr + " " + client.LastNameAr).Trim(),
    //                    ProductName = "التمويل الشخصى",
    //                    ProviderName = provider.NameAr,
    //                    ProviderAddress = provider.Address,
    //                    ProviderCR = provider.CrNumber,
    //                    Address = address?.City_L2 + "," + address?.PostCode + "," + address?.Street
    //                    + "," + address?.Street_L2 + "," + address?.District + "," +
    //                    address?.UnitNumber + "," + address?.AdditionalNumber + "," + address?.ZipCode + ","
    //                    + address?.BuildingNumber + "," + address?.City,

    //                    BirthDate = client.DateOfBirth,
    //                    Nationality = nationality?.NameAr,
    //                    Phone = user.PhoneNumber,
    //                    StartDate = userFunding.LoanStartDate,
    //                    EndDate = userFunding.LoanEndDate,
    //                    //ProductDesc = inquiry.PersonalLoansProduct.NameAr
    //                };
    //                var res = GenerateFileFromPolicyData(data, "NQDIAgreement", out string exp);
    //                string fileName = "agreement_" + userFunding.ExternalId + "_" + data.ProductDesc + ".pdf";
    //                string filePath = _settings.AttachmentSettings.Agreement;
    //                System.IO.File.WriteAllBytes(Path.Combine(filePath, fileName), res);
    //                agreement.SetFileData(fileName, filePath);                    
    //                await _unitOfWork.Agreement.AddAsync(agreement, token);
    //            }


    //            await _unitOfWork.CompleteAsync(token);
    //            output.StatusCode = 1;
    //            output.ReferenceId = input?.ReferenceId;
    //            log.SetError(output.StatusCode.ToString(), JsonConvert.SerializeObject(output.Errors));
    //            log.InnerException = "Success";
    //            await _unitOfWorkLog.PrividerNotificationLog.AddAsync(log, token);
    //            await _unitOfWorkLog.CompleteAsync(token);
    //            return output;
    //        }
    //        catch (Exception ex)
    //        {
    //            output.StatusCode = 0;
    //            output.Errors = new List<ErrorDto> {
    //                new ErrorDto {
    //                    Code = ErrorCodeEnum.IncorrectDataMissing.ToString() ,
    //                    Field="ReferenceId" ,
    //                    Message="Server Exception" } };
    //            log.SetError(output.StatusCode.ToString(), JsonConvert.SerializeObject(output.Errors));
    //            log.InnerException = ex.ToString();
    //            await _unitOfWorkLog.PrividerNotificationLog.AddAsync(log, token);
    //            await _unitOfWorkLog.CompleteAsync(token);
    //            Serilog.Log.Error(ex, ex.ToString());

    //            return output;

    //        }

    //    }
    //    private byte[] GenerateFileFromPolicyData(object data, string ReportType, out string ex)
    //    {
    //        ex = string.Empty;
    //        try
    //        {
    //            string dataJsonString = JsonConvert.SerializeObject(data);
    //            ReportGenerationModelDto reportGenerationModel = new ReportGenerationModelDto();
    //            reportGenerationModel.ReportType = ReportType;// "NQDIInvoice";
    //            reportGenerationModel.ReportDataAsJsonString = dataJsonString;
    //            HttpClient client = new HttpClient();
    //            string reportGenerationModelAsJson = JsonConvert.SerializeObject(reportGenerationModel);
    //            var httpContent = new StringContent(reportGenerationModelAsJson, Encoding.UTF8, "application/json");
    //            string url = _settings.AttachmentSettings.PdfGenerateUrl;// "https://localhost:7276/api/PolicyPdfGenerator/Post";
    //            HttpResponseMessage response = client.PostAsync(url, httpContent).GetAwaiter().GetResult();
    //            var pdfGeneratorResult = response.Content.ReadAsStringAsync().Result;
    //            if (response.IsSuccessStatusCode)
    //            {
    //                return JsonConvert.DeserializeObject<byte[]>(pdfGeneratorResult);
    //            }
    //            return null;
    //        }
    //        catch (Exception exp)
    //        {
    //            ex = exp.ToString();
    //            return null;
    //        }
    //    }

    //    private string UploadfundingResponseFile(AttachmentDto item)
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

    //}
}