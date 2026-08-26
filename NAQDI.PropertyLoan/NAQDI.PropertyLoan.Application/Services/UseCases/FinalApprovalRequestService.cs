
//using CREDIT.Core;
//using CREDIT.Core.Dto.Integraion.Approval;
//using CREDIT.Core.Dto.Integraion.SMS;
//using CREDIT.Core.Entities.Approval;
//using CREDIT.Core.Enum;
//using CREDIT.Core.Global;
//using CREDIT.Core.Inegration.Funding;
//using CREDIT.PropertyLoan.Application.Services.UseCases;
//using CREDIT.Core.UnitOfWork;
//using Newtonsoft.Json;
//using System;
//using System.Threading.Tasks;
//using CREDIT.Auth.Core.Enum;
//using CREDIT.Auth.Core.Helpers;
//using IUtilities = CREDIT.Core.Helpers.IUtilities;
//using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;
//using CREDIT.Core.Entities.Funding;
//using System.Collections.Generic;
//using CREDIT.Infrastructure.Resources;
//using CREDIT.Core.Dto.Integraion.Funding;
//using System.Net;
//using CREDIT.Core.Entities.Logs.Logging;
//using System.Configuration;
//using System.Net.Http;
//using System.Text;
//using QRCoder;
//using static System.Runtime.CompilerServices.RuntimeHelpers;
//using System.IO;
//using CREDIT.Core.Notifications;
//using CREDIT.Core.Dto.Integraion.Email;
//using System.Threading;
//using Newtonsoft.Json.Linq;
//using CREDIT.Application.DTO.Dto.CREDIT.Notification.Input;
//using CREDIT.Application.DTO.Dto.CREDIT.Funding.Input;
//using CREDIT.Application.DTO.Dto.CREDIT.Notification.Output;
//using CREDIT.Integration.Application.Integration.Services.Integration.Interfaces;
//using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
//using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
//using CREDIT.Integration.Core.Dto.IDto;
//using CREDIT.Integration.Core.Enum;

//using IEmailNotification = CREDIT.Core.Notifications.IEmailNotification;
//using ISmsNotification = CREDIT.Core.Notifications.ISmsNotification;
//using DeviceDetectorNET.Class;
//using CREDIT.Core.Entities.Lookups;
//namespace CREDIT.PropertyLoan.Application.Services.UseCases
//{

//    public class FinalApprovalRequestService : IFinalApprovalRequestService
//    {
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly IUnitOfWorkLog _unitOfWorkLog;
//        private readonly GlobalInfo _globalInfo;
//        private readonly AppSettingsConfiguration _settings;
//        private readonly IUtilities _utilities;
//        private readonly IFundingProviderFactory _fundingProviderFactory;
//        private readonly ISmsNotification _smsProvider;
//        private readonly IEmailNotification _emailSender; 
//        
//        private readonly CREDIT.Auth.Core.UnitOfWork.IUnitOfWork _authUnitofwork;
//        private readonly CREDIT.Integration.Core.UnitOfWork.IUnitOfWork _intgUnitofwork;
//        private readonly IYakeenService _yakeenService;
//        public FinalApprovalRequestService(IUnitOfWork unitOfWork,
//             GlobalInfo globalInfo,
//             AppSettingsConfiguration settings,
//             IUtilities utilities,
//             IFundingProviderFactory fundingProviderFactory,
//             ISmsNotification smsProvider,
//             IEmailNotification emailSender, 
//             IFileService fileService,
//             CREDIT.Auth.Core.UnitOfWork.IUnitOfWork authUnitofwork,
//             CREDIT.Integration.Core.UnitOfWork.IUnitOfWork intgUnitofwork,
//             IYakeenService yakeenService,
//             IUnitOfWorkLog unitOfWorkLog)
//        {
//            this._unitOfWork = unitOfWork;
//            _globalInfo = globalInfo;
//            _settings = settings;
//            _utilities = utilities;
//            _fundingProviderFactory = fundingProviderFactory;
//            _smsProvider = smsProvider;
//            _emailSender = emailSender; 
//            
//            _authUnitofwork = authUnitofwork;
//            _intgUnitofwork = intgUnitofwork;

//            _yakeenService = yakeenService;
//            _unitOfWorkLog = unitOfWorkLog;
//        }

//        public async Task SubmitFinalApprovalRequest(string key , int productTypeId, CancellationToken token)
//        {
//            Serilog.Log.Information("SubmitFinalApprovalRequest started");

//            var queueItem = _unitOfWork.ApprovementQueue.GetListOfQueueItemByProvider(key,token).Result;

//            if (queueItem == null)
//            {
//                Serilog.Log.Information("SubmitFinalApprovalRequest queueItems == null");

//                return;
//            }
//            try
//            {
//                var dateBefore = DateTime.Now;

//                string referenceId = queueItem.ReferenceId;
//                var FundingResponse = _unitOfWork.FundingResponse.GetFunding(referenceId , productTypeId,token ).Result;
//                if (FundingResponse == null)
//                {
//                    Serilog.Log.Information("SubmitFinalApprovalRequest Funding Response not found");

//                    queueItem.SetError("Funding Response not found");
//                    await _unitOfWork.CompleteAsync(token);
//                    return;
//                }

//                var provider = _unitOfWork.Provider.GetById(FundingResponse.ProviderId,token).Result;
//                if (provider == null)
//                {
//                    Serilog.Log.Information("SubmitFinalApprovalRequest provider not found");

//                    queueItem.SetError("provider not found");
//                    await _unitOfWork.CompleteAsync(token);
//                    return;
//                }

//                var user = _unitOfWork.User.GetByIdAsync(queueItem.CreateUser,token).Result;
//                if (user == null)
//                {
//                    Serilog.Log.Information("SubmitFinalApprovalRequest user not found");

//                    queueItem.SetError("user not found");
//                    await _unitOfWork.CompleteAsync(token);
//                    return;
//                }

//                var inquiry = _unitOfWork.InquiryRequest.GetFirstOrDefault(FundingResponse.ExternalId, productTypeId,token).Result;
//                if (inquiry == null)
//                {
//                    Serilog.Log.Information("SubmitFinalApprovalRequest inquiry not found");

//                    queueItem.SetError("inquiry not found");
//                    await _unitOfWork.CompleteAsync(token);
//                    return;
//                }

//                var userIban = _unitOfWork.UserIban.GetUserIban(inquiry.ExternalId, provider.Id,token).Result;
//                if (userIban == null)
//                {
//                    Serilog.Log.Information("SubmitFinalApprovalRequest user iban not found");

//                    queueItem.SetError("user iban not found");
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

//                queueItem.IsLocked = true;
//                await _unitOfWork.CompleteAsync(token);

//                FinalApprovalRequest approvalRequest = _unitOfWork.FinalApprovalRequest.GetFirstOrDefault(FundingResponse.ReferenceId ,productTypeId ,token).Result;
//                if (approvalRequest == null)
//                {
//                    approvalRequest = Mapper.MapperObject.Mapper.Map<FinalApprovalRequest>(inquiry);

//                    Mapper.MapperObject.Mapper.Map(userIban, approvalRequest);
//                    Mapper.MapperObject.Mapper.Map(provider, approvalRequest);

//                    approvalRequest.ReferenceId = FundingResponse.ReferenceId;
//                    approvalRequest.Id = 0;

//                    await _unitOfWork.FinalApprovalRequest.AddAsync(approvalRequest,token);
//                    await _unitOfWork.CompleteAsync(token);
//                    Serilog.Log.Information("SubmitFinalApprovalRequest FinalApprovalRequest added");

//                }

//                var yakeenAddresssOutput = await _yakeenService.SaudiOrNonSaudiAddressByNin(user.ClientId, inquiry.ClientDateOfBirth,token);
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
//                    },token);
//                    await _authUnitofwork.CompleteAsync(token);
//                    await _unitOfWork.CompleteAsync(token);
//                    return;
//                }

//                user.YakeenAddressId = yakeenAddresssOutput?.Result?.personNationalAddressInfo?.Addresses[0]?.Id;

//                var clientaddress = await _intgUnitofwork.YakeenAddress.GetByIdAsync(user.YakeenAddressId.Value,token);
//                FinalApprovalRequestDto requestModel = new FinalApprovalRequestDto();

//                Mapper.MapperObject.Mapper.Map(approvalRequest, requestModel, typeof(FinalApprovalRequest), typeof(FinalApprovalRequestDto));
//                Mapper.MapperObject.Mapper.Map(clientaddress, requestModel, typeof(YakeenAddress), typeof(FinalApprovalRequestDto));

//                queueItem.ServiceRequest = JsonConvert.SerializeObject(requestModel);
//                //add requested attachments by client.
//                var requiredToUploadAttachments = await _unitOfWork.RequestedProviderAttachment.GetAllRequestedFiles((int)provider.Id, inquiry.ExternalId,token);
//                if (requiredToUploadAttachments?.Count > 0)
//                {
//                    requestModel.AttachmentToUploadByClients = new List<FundingRequestAttachment>();
//                    requiredToUploadAttachments.ForEach(item =>
//                    {
//                        requestModel.AttachmentToUploadByClients.Add(new FundingRequestAttachment(item.AttachmentCode, _mediator.GetFile(item.ActualPath), item.ActualFileName));
//                    });
//                }

//                FinalApprovalResponseDto result = fundingProvider.GetFinalApprove(requestModel, user.Id, GlobalInfo.Channel, FundingResponse.ExternalId ,   ProductTypeEnum.PropertyLoan,token);
//                queueItem.ServiceResponse = JsonConvert.SerializeObject(result);
//                queueItem.ServiceResponseTimeInSeconds = DateTime.Now.Subtract(dateBefore).TotalSeconds;

//                if (result == null || result.StatusCode != StatusCodeEnum.Success)
//                {
//                    Serilog.Log.Information("SubmitFinalApprovalRequest Failed To Send Final Approval");

//                    queueItem.SetError("Failed To Send Final Approval");
//                    await _unitOfWork.CompleteAsync(token);
//                    return;
//                }

//                FinalApprovalResponse response = CREDIT.PropertyLoan.Application.Mapper.MapperObject.Mapper.Map<FinalApprovalResponse>(result);
//                response.ReferenceId = referenceId;
//                response.CreateUserName = _globalInfo.UserName;
//                response.FinalApprovalRequestId = approvalRequest.Id;
//                response.CreateDate = DateTime.Now;
//                response.CreateUser = user.Id;
//                response.CreateUserName = user.UserName;
//                response.QuotationNo = result.QuotationNo;
//                string status = string.Empty;

//                if (response.StatusCode == StatusCodeEnum.Success)
//                {
//                    UserLoan loan = Mapper.MapperObject.Mapper.Map<UserLoan>(FundingResponse);
//                    loan.CreateDate = DateTime.Now;
//                    loan.ProductTypeId = inquiry.ProductTypeId;
//                    loan.ProviderId = provider.Id;
//                    loan.ProviderName = provider.Key;
//                    loan.UserId = user.Id;
//                    loan.Id = 0;
//                    var oldLoan = await _unitOfWork.UserLoan.GetLoanByReferenceId(queueItem.ReferenceId, token);
//                    if ((oldLoan is null))
//                    {

//                        Serilog.Log.Information("SubmitFinalApprovalRequest user loan added");
//                        await _unitOfWork.UserLoan.AddAsync(loan,token);// add onl if not exist.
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
//                await _unitOfWork.FinalApprovalResponse.AddAsync(response,token);
//                await _unitOfWork.CompleteAsync(token);
//                Serilog.Log.Information("SubmitFinalApprovalRequest FinalApprovalResponse AddAsync");
//                var smsModel = SmsRequestDto.Create(
//                       Email: user.Email,
//                       ProductType: (int)ProductTypeEnum.PersonalLoan,
//                       QuotationNo: FundingResponse.QuotationNo,
//                       SystemUrl: _settings.SystemUrl.ProfileUrl,
//                       PhoneNumber: user.PhoneNumber,
//                       MessageBody: "",
//                       SmsTemplate: "SMSLoanDone",
//                       Otp: "",
//                       Provider: "",
//                       Method: SMSMethodEnum.LoanDone.ToString(),
//                       Module: ProductTypeEnum.PersonalLoan.ToString(),
//                       Channel: "",
//                       ReferenceId: user.ClientId,
//                       LinkToBeShortened: "",
//                       Status: status,
//                       BankName: provider.Key);                
//                var smsOutput = _smsProvider.SendSmsAsync(smsModel,token).Result;
//                if (!smsOutput)
//                {
//                    queueItem.SetError("Failed to send sms");                    
//                    queueItem.ErrorCode = 0;
//                    await _unitOfWork.CompleteAsync(token);
//                    return;
//                }
                
//                SendEmailInput model = SendEmailInput.Create(approvalRequest.CreateDate.ToString(), MailMethodsEnum.LoanDone, provider.Key,
//                                            FundingResponse.QuotationNo, user.Email,
//                                            ProductTypeEnum.PropertyLoan.ToString(),
//                                            user.Id, user.ClientId, (int)ProductTypeEnum.PropertyLoan, Lang: "En", Status: status);

//                bool emailRes = _emailSender.SendMailAsync(model,token).Result;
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
//                return;
//            }
//        }

//        //we add Signed Contracts By Nafith to user loan
//        public async Task<NotificationOutputDto> AddSignedContractsByNafithNotification(SignNafithContractNotificationInPutDto input, int productTypeId ,CancellationToken token)
//        {
//            var log = PrividerNotificationLog.Create("AddSignedContractsByNafithNotification", _utilities.GetServerIp(), "Nafith", _utilities.GetUserAgent(),
//                _utilities.GetUserIp(), JsonConvert.SerializeObject(input));

//            NotificationOutputDto output = new NotificationOutputDto();
//            try
//            {
//                if (input is null)
//                {
//                    output.StatusCode = 0;
//                    output.Errors = new List<ErrorDto> {
//                    new ErrorDto {
//                        Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
//                        Field="Request" ,
//                        Message="Request is null" } };
//                    log.SetError(output.StatusCode.ToString(), JsonConvert.SerializeObject(output.Errors));
//                    await _unitOfWorkLog.PrividerNotificationLog.AddAsync(log, token);
//                    await _unitOfWorkLog.CompleteAsync(token);
//                    return output;
//                }

//                if (string.IsNullOrEmpty(input.ReferenceId))
//                {
//                    output.StatusCode = 0;
//                    output.Errors = new List<ErrorDto> {
//                    new ErrorDto {
//                        Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
//                        Field="ReferenceId" ,
//                        Message="Reference Id is null" } };
//                    log.SetError(output.StatusCode.ToString(), JsonConvert.SerializeObject(output.Errors));
//                    await _unitOfWorkLog.PrividerNotificationLog.AddAsync(log   ,token);
//                    await _unitOfWorkLog.CompleteAsync(token);
//                    return output;
//                }

//                var userFunding = await _unitOfWork.FundingResponse.GetFunding(input.ReferenceId , productTypeId,token);
//                if (userFunding is null)
//                {
//                    output.StatusCode = 0;
//                    output.Errors = new List<ErrorDto> {
//                    new ErrorDto {
//                        Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
//                        Field="ReferenceId" ,
//                        Message="Reference Id Not valid" } };
//                    log.SetError(output.StatusCode.ToString(), JsonConvert.SerializeObject(output.Errors));
//                    await _unitOfWorkLog.PrividerNotificationLog.AddAsync(log,token);
//                    await _unitOfWorkLog.CompleteAsync(token);
//                    return output;
//                }

//                var userApprovmentQueue = await _unitOfWork.ApprovementQueue.GetQueueItemByExternalId(userFunding.ExternalId,token);
//                if (userApprovmentQueue is null)
//                {
//                    output.StatusCode = 0;
//                    output.Errors = new List<ErrorDto> {
//                    new ErrorDto {
//                        Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
//                        Field="ReferenceId" ,
//                        Message="Reference Id Not Submitted" } };
//                    log.SetError(output.StatusCode.ToString(), JsonConvert.SerializeObject(output.Errors));
//                    await _unitOfWorkLog.PrividerNotificationLog.AddAsync(log,token);
//                    await _unitOfWorkLog.CompleteAsync(token);
//                    return output;
//                }

//                var userLoan = await _unitOfWork.UserLoan.GetLoanByReferenceId(input.ReferenceId,token);
//                if (userLoan is null)
//                {
//                    output.StatusCode = 0;
//                    output.Errors = new List<ErrorDto> {
//                    new ErrorDto {
//                        Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
//                        Field="ReferenceId" ,
//                        Message="User don't have product" } };
//                    log.SetError(output.StatusCode.ToString(), JsonConvert.SerializeObject(output.Errors));
//                    await _unitOfWorkLog.PrividerNotificationLog.AddAsync(log, token);
//                    await _unitOfWorkLog.CompleteAsync(token);
//                    return output;
//                }


//                userLoan.IsContractSignedByNafith = input?.StatusCode == 1 ? true : false;
//                if (userLoan.IsContractSignedByNafith.HasValue && userLoan.IsContractSignedByNafith.Value)
//                {
//                    userLoan.SignedLoanContractAttachment = new List<SignedLoanContractAttachment>();
//                    if (input?.Attachmentfromfinanceprovider?.Count > 0)
//                    {
//                        foreach (var item in input?.Attachmentfromfinanceprovider)
//                        {
//                            var attach = SignedLoanContractAttachment.Create(input.ReferenceId, input.StatusDescription, item.AttachmentCode,
//                                userLoan?.UserId, item.AttachmentNameAr, item.AttachmentNameEn);
                            
//                            attach.FileName = UploadfundingResponseFile(item,token);
//                            if (string.IsNullOrEmpty(attach.FileName))
//                            {
//                                throw new AppException(ExceptionEnum.FailedToSavefundingResponse);
//                            }
//                            userLoan.SignedLoanContractAttachment.Add(attach);
//                            await _unitOfWork.SignedLoanContractAttachment.AddAsync(attach, token);
//                        }
//                    }
//                }

//                //Add invoice here 
//                Invoice oldInvoice =await _unitOfWork.Invoice.GetByRefIdAsync(userApprovmentQueue?.ReferenceId   ,token);
//                if (oldInvoice == null)
//                {
//                    var serialNo = _utilities.GetNewReferenceId();
//                    var url = string.Format("http://chart.apis.google.com/chart?cht=qr&chs={1}x{2}&chl={0}", serialNo, 100, 100);
//                    WebResponse response = default(WebResponse);
//                    Stream remoteStream = default(Stream);
//                    StreamReader readStream = default(StreamReader);
//                    WebRequest request = WebRequest.Create(url);
//                    response = request.GetResponse();
//                    remoteStream = response.GetResponseStream();
//                    readStream = new StreamReader(remoteStream);
//                    System.Drawing.Image img = System.Drawing.Image.FromStream(remoteStream);

//                    string QrCodePath = Path.Combine(_settings.AttachmentSettings.QrCode, "qrCode_" + serialNo + ".png");
//                    img.Save(QrCodePath);
//                    response.Close();
//                    remoteStream.Close();
//                    readStream.Close();

//                    var invoice = new Invoice
//                    {
//                        CreateDate = DateTime.Now,
//                        CreateUser = userLoan?.UserId,
//                        CreateUserName = userLoan?.UserName,
//                        ExternalId = userLoan?.ExternalId,
//                        ProviderId = userApprovmentQueue.ProviderId,
//                        ProviderName = userApprovmentQueue.ProviderName,
//                        ReferenceId = userApprovmentQueue?.ReferenceId,
//                        SerialNo = serialNo,
//                        QRCode = QrCodePath
//                    };

//                    var user = await _unitOfWork.User.GetByIdAsync(userApprovmentQueue?.CreateUser,token);
//                    var provider = await _unitOfWork.Provider.GetById(userApprovmentQueue.ProviderId,token);


//                    GenerateInvoiceInputDto data = new GenerateInvoiceInputDto
//                    {
//                        CreationDate = DateTime.Now,
//                        ClientId = user.ClientId,
//                        SerialNo = invoice.SerialNo,
//                        ProductName = "Property Loan",
//                        ProviderNameAr = provider.NameAr,
//                        ProviderNameEn = provider.NameEn,
//                        LoanAmount = userFunding.AdminFees,
//                        Address = provider.Address,
//                        CrNumber = provider.CrNumber,
//                        VatNumber = provider.VatNumber,
//                        QRCode = QrCodePath
//                    };
//                    data.Fees = (userLoan.LoanAmount * 15 / 100);
//                    data.TotalAmount = data.Fees + userLoan.LoanAmount;

//                    var res = GenerateInvoiceFileFromPolicyData(data, out string exp);
//                    string fileName = "invoice_" + invoice.SerialNo + ".pdf";
//                    string filePath = _settings.AttachmentSettings.Invoice;

//                    File.WriteAllBytes(Path.Combine(filePath, fileName), res);

//                    invoice.InvoiceFile = new List<InvoiceFile>();
//                    invoice.InvoiceFile.Add(new InvoiceFile
//                    {
//                        ServerIp = _utilities.GetServerIp(),
//                        FilePath = filePath,
//                        FileName = fileName,
//                        CreateDate = DateTime.Now,
//                        CreateUser = userLoan?.UserId,
//                        CreateUserName = userLoan?.UserName
//                    });
//                    _unitOfWork.Invoice.AddAsync(invoice,token);
//                }
//                await _unitOfWork.CompleteAsync(token);
//                output.StatusCode = 1;
//                output.ReferenceId = input?.ReferenceId;
//                log.SetError(output.StatusCode.ToString(), JsonConvert.SerializeObject(output.Errors));
//                log.InnerException = "Success";
//                await _unitOfWorkLog.PrividerNotificationLog.AddAsync(log, token);
//                await _unitOfWorkLog.CompleteAsync(token);
//                return output;

//            }
//            catch (Exception ex)
//            {
//                Serilog.Log.Error(ex, ex.ToString());

//                output.StatusCode = 0;
//                output.Errors = new List<ErrorDto> {
//                    new ErrorDto {
//                        Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
//                        Field="ReferenceId" ,
//                        Message="Server Exception" } };
//                log.SetError(output.StatusCode.ToString(), JsonConvert.SerializeObject(output.Errors));
//                log.InnerException = ex.ToString();
//                await _unitOfWorkLog.PrividerNotificationLog.AddAsync(log   ,token);
//                await _unitOfWorkLog.CompleteAsync(token);
//                return output;

//            }
//        }

//        private byte[] GenerateInvoiceFileFromPolicyData(object invoiceData, out string ex)
//        {
//            ex = string.Empty;
//            try
//            {
//                string invoiceDataJsonString = JsonConvert.SerializeObject(invoiceData);
//                ReportGenerationModelDto reportGenerationModel = new ReportGenerationModelDto();
//                reportGenerationModel.ReportType = "NQDIInvoice";
//                reportGenerationModel.ReportDataAsJsonString = invoiceDataJsonString;
//                HttpClient client = new HttpClient();
//                string reportGenerationModelAsJson = JsonConvert.SerializeObject(reportGenerationModel);
//                var httpContent = new StringContent(reportGenerationModelAsJson, Encoding.UTF8, "application/json");
//                string url = "https://localhost:7180/api/PolicyPdfGenerator/Post";
//                HttpResponseMessage response = client.PostAsync(url, httpContent).GetAwaiter().GetResult();
//                var pdfGeneratorResult = response.Content.ReadAsStringAsync().Result;
//                if (response.IsSuccessStatusCode)
//                {
//                    return JsonConvert.DeserializeObject<byte[]>(pdfGeneratorResult);
//                }
//                return null;
//            }
//            catch (Exception exp)
//            {
//                ex = exp.ToString();
//                return null;
//            }
//        } 
       
//        private string UploadfundingResponseFile(AttachmentDto item,CancellationToken token)
//        {
//            if (item.AttachmentFile == null && item.AttachmentFileName != null)
//            {
//                using (var webClient = new WebClient())
//                {
//                    item.AttachmentFile = webClient.DownloadData(item.AttachmentFileName);
//                }
//            }
//            if (item.AttachmentFile == null)
//                return null;

//            var attachName = _mediator.UploadFile(item.AttachmentFile, item.AttachmentNameEn);
//            return attachName;
//        }

//    }
//}