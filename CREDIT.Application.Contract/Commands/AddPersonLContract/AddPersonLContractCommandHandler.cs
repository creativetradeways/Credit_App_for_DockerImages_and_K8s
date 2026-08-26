using MediatR;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Core;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Logs.Logging;
using CREDIT.Core.Global;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.UnitOfWork;
using CREDIT.Infrastructure.Service.Log;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;
using IEmailNotification = CREDIT.Core.Notifications.IEmailNotification;
using ISmsNotification = CREDIT.Core.Notifications.ISmsNotification;
using IUtilities = CREDIT.Core.Helpers.IUtilities;
using CREDIT.Core.Helpers;
using CREDIT.Infrastructure.File.UploadFileByte;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.Notification.Output;
using CREDIT.Application.Contract.Services.Interface;

namespace CREDIT.Application.Contract.Commands.AddPersonLContract
{
    public class AddPersonLContractCommandHandler : IRequestHandler<AddPersonLContractCommand, NotificationOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;
        private readonly IUtilities _utilities;
        private readonly IFundingProviderFactory _fundingProviderFactory;
        private readonly ISmsNotification _smsProvider;
        private readonly IEmailNotification _emailSender;
        private readonly IMediator _mediator;
        private readonly CREDIT.Integration.Core.UnitOfWork.IUnitOfWork _intgUnitofwork;
        private readonly IYakeenService _yakeenService;
        private readonly IPdfGeneration _PdfGeneration;
        private readonly ICommissionCalculator _commissionCalculator;

        public AddPersonLContractCommandHandler(IUnitOfWork unitOfWork,
             GlobalInfo globalInfo,
             AppSettingsConfiguration settings,
             IUtilities utilities,
             IFundingProviderFactory fundingProviderFactory,
             ISmsNotification smsProvider,
             IEmailNotification emailSender,
             IMediator mediator,
             CREDIT.Integration.Core.UnitOfWork.IUnitOfWork intgUnitofwork,
             IYakeenService yakeenService,
             IPdfGeneration pdfGeneration,
             ICommissionCalculator commissionCalculator)
        {
            this._unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _settings = settings;
            _utilities = utilities;
            _fundingProviderFactory = fundingProviderFactory;
            _smsProvider = smsProvider;
            _emailSender = emailSender;
            _mediator = mediator;
            _intgUnitofwork = intgUnitofwork;
            _yakeenService = yakeenService;
            _PdfGeneration = pdfGeneration;
            _commissionCalculator = commissionCalculator;
        }

        public async Task<NotificationOutputDto> Handle(AddPersonLContractCommand request, CancellationToken token)
        {
            var log = PrividerNotificationLog.Create("AddSignedContractsByNafithNotification", _utilities.GetServerIp(), "Nafith", _utilities.GetUserAgent(),
               _utilities.GetUserIp(), JsonConvert.SerializeObject(request.input));

            NotificationOutputDto output = new NotificationOutputDto();
            try
            {
                if (request.input is null)
                {
                    await SetError(log, output, "Request is null", "Request", token);
                    return output;
                }

                if (string.IsNullOrEmpty(request.input.ReferenceId))
                {
                    await SetError(log, output, "Reference Id is null", "ReferenceId", token);
                    return output;
                }

                var userFunding = await _unitOfWork.FundingResponse.GetFunding(request.input.ReferenceId, request.ProductTypeId, token);
                if (userFunding is null)
                {
                    await SetError(log, output, "Reference Id Not valid", "ReferenceId", token);
                    return output;
                }

                var userApprovmentQueue = await _unitOfWork.ApprovementQueue.GetQueueItemByExternalAndReferenceId(userFunding.ExternalId, userFunding.ReferenceId, token);
                if (userApprovmentQueue is null)
                {
                    await SetError(log, output, "Reference Id Not Submitted", "ReferenceId", token);
                    return output;
                }

                var userLoan = await _unitOfWork.UserLoan.GetLoanByReferenceId(request.input.ReferenceId, token);
                if (userLoan is null)
                {
                    await SetError(log, output, "User don't have product", "ReferenceId", token);
                    return output;
                }

                userLoan.IsContractSignedByNafith = request.input?.StatusCode == 1 ? true : false;
                await CreateSignedLoanContractAttachment(request, userLoan, token);
                await CreateInvoice(userFunding, userApprovmentQueue, userLoan, token);
                await CreateAgreement(request, userFunding, userApprovmentQueue, userLoan, token);

                await _unitOfWork.CompleteAsync(token);
                output.StatusCode = 1;
                output.ReferenceId = request.input?.ReferenceId;
                log.SetError(output.StatusCode.ToString(), JsonConvert.SerializeObject(output.Errors));
                log.InnerException = "Success";
                //await _unitOfWorkLog.PrividerNotificationLog.AddAsync(log, token);
                //await _unitOfWorkLog.CompleteAsync(token);
                await _mediator.Publish(new NqdiLogEvent
                {
                    Log = log
                }, token);
                return output;

            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.ToString());
                log.InnerException = ex.ToString();
                await SetError(log, output, "Server Exception: " + ex.ToString(), "ReferenceId", token);
                return output;
            }
        }

        private async Task SetError(PrividerNotificationLog log, NotificationOutputDto output, string message, string field, CancellationToken token)
        {
            output.StatusCode = 0;
            output.Errors = new List<ErrorDto> {
                    new ErrorDto {
                        Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
                        Field= field ,
                        Message= message } };
            log.SetError(output.StatusCode.ToString(), JsonConvert.SerializeObject(output.Errors));
            Serilog.Log.Error(JsonConvert.SerializeObject(output.Errors));

            // await _unitOfWorkLog.PrividerNotificationLog.AddAsync(log, token);
            // await _unitOfWorkLog.CompleteAsync(token);
            await _mediator.Publish(new NqdiLogEvent
            {
                Log = log
            }, token);
        }

        private async Task CreateAgreement(AddPersonLContractCommand request, FundingResponse userFunding, ApprovementQueue userApprovmentQueue, UserLoan userLoan, CancellationToken token)
        {
            try
            {
                Agreement oldAgreement = await _unitOfWork.Agreement.GetByRefIdAsync(userApprovmentQueue?.ReferenceId, token);
                if (oldAgreement != null)
                    return;

                var agreement = Agreement.Create(userLoan?.UserId, userLoan?.UserName, userApprovmentQueue?.ExternalId, userApprovmentQueue.ProviderId,
                    userApprovmentQueue.ProviderName, userApprovmentQueue?.ReferenceId, _utilities.GetServerIp());

                var user = await _unitOfWork.User.GetByIdAsync(userApprovmentQueue?.CreateUser, token);
                var client = await _intgUnitofwork.YakeenClient.GetLatestYakeenClient(user.ClientId, token);
                var address = await _intgUnitofwork.YakeenAddress.GetLatestYakeenAddress(user.ClientId, token);
                var nationality = await _unitOfWork.Nationality.GetByCode(client.NationalityCode, token);

                var provider = await _unitOfWork.Provider.GetById(userApprovmentQueue.ProviderId, token);
                var inquiry = await _unitOfWork.InquiryRequest.GetFirstOrDefault(userFunding.ExternalId, request.ProductTypeId, token);
                var data = new GenerateAgreementInputDto
                {
                    CreatedDate = DateTime.Now,
                    ClientName = (client.FirstNameAr + " " + client.MiddelNameAr + " " + client.LastNameAr).Trim(),
                    ProductName = "التمويل الشخصى",
                    ProviderName = provider.NameAr,
                    ProviderAddress = provider.Address,
                    ProviderCR = provider.CrNumber,
                    Address = address?.City_L2 + "," + address?.PostCode + "," + address?.Street
                    + "," + address?.Street_L2 + "," + address?.District + "," +
                    address?.UnitNumber + "," + address?.AdditionalNumber + "," + address?.ZipCode + ","
                    + address?.BuildingNumber + "," + address?.City,

                    BirthDate = client.DateOfBirth,
                    Nationality = nationality?.NameAr,
                    Phone = user.PhoneNumber,
                    StartDate = userFunding.LoanStartDate,
                    EndDate = userFunding.LoanEndDate,
                    ProductDesc = inquiry.PersonalLoansProduct.NameAr
                };
                var res = _PdfGeneration.GenerateFileFromPolicyData(data, "NQDIAgreement", token, out string exp);
                string fileName = "agreement_" + userFunding.ExternalId + "_" + data.ProductDesc + ".pdf";
                string filePath = _settings.AttachmentSettings.Agreement;
                File.WriteAllBytes(Path.Combine(filePath, fileName), res);
                agreement.SetFileData(fileName, filePath);
                await _unitOfWork.Agreement.AddAsync(agreement, token);
                await _unitOfWork.CompleteAsync(token);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.ToString());
                throw new AppException($"Error while creating agreement: {ex.Message}");
            }
        }

        //private async Task CreateInvoice(FundingResponse userFunding, ApprovementQueue userApprovmentQueue, UserLoan userLoan, CancellationToken token)
        //{
        //    Invoice oldInvoice = await _unitOfWork.Invoice.GetByRefIdAsync(userApprovmentQueue?.ReferenceId, token);
        //    if (oldInvoice != null)
        //        return;

        //    try
        //    {
        //        var serialNo = _utilities.GetNewReferenceId();
        //        //var url = string.Format("http://chart.apis.google.com/chart?cht=qr&chs={1}x{2}&chl={0}", serialNo, 100, 100);
        //        //WebResponse response = default(WebResponse);
        //        //Stream remoteStream = default(Stream);
        //        //StreamReader readStream = default(StreamReader);
        //        //WebRequest model = WebRequest.Create(url);
        //        //response = model.GetResponse();
        //        //remoteStream = response.GetResponseStream();
        //        //readStream = new StreamReader(remoteStream);
        //        //System.Drawing.Image img = System.Drawing.Image.FromStream(remoteStream);

        //        string QrCodePath = Path.Combine(_settings.AttachmentSettings.QrCode, "qrCode_" + serialNo + ".png");
        //        //img.Save(QrCodePath);
        //        //response.Close();
        //        //remoteStream.Close();
        //        //readStream.Close();

        //        var invoice = new Invoice
        //        {
        //            CreateDate = DateTime.Now,
        //            CreateUser = userLoan?.UserId,
        //            CreateUserName = userLoan?.UserName,
        //            ExternalId = userLoan?.ExternalId,
        //            ProviderId = userApprovmentQueue.ProviderId,
        //            ProviderName = userApprovmentQueue.ProviderName,
        //            ReferenceId = userApprovmentQueue?.ReferenceId,
        //            SerialNo = serialNo,
        //            QRCode = QrCodePath
        //        };

        //        var user = await _unitOfWork.User.GetByIdAsync(userApprovmentQueue?.CreateUser, token);
        //        var provider = await _unitOfWork.Provider.GetById(userApprovmentQueue.ProviderId, token);



        //        #region Commented Unuse Code for Invoice

        //        // Commented No need this as we are reading doing Commission calculation based on Commission Calculator Settings//

        //        //var data = new GenerateInvoiceInputDto
        //        //{
        //        //    CreationDate = DateTime.Now,
        //        //    ClientId = user.ClientId,
        //        //    SerialNo = invoice.SerialNo,
        //        //    ProductName = "Personal Loan",
        //        //    ProviderNameAr = provider.NameAr,
        //        //    ProviderNameEn = provider.NameEn,
        //        //    LoanAmount = userFunding.AdminFees,
        //        //    Address = provider.Address,
        //        //    CrNumber = provider.CrNumber,
        //        //    VatNumber = provider.VatNumber,
        //        //    QRCode = QrCodePath
        //        //};
        //        //data.Fees = (userLoan.LoanAmount * 15 / 100);
        //        //data.TotalAmount = data.Fees + userLoan.LoanAmount;
        //        // Commented No need this as we are reading doing Commission calculation based on Commission Calculator Settings//


        //        // Commented No need this as we are using Dev Express For PDF Generation//

        //        //var res = _PdfGeneration.GenerateFileFromPolicyData(data, "NQDIInvoice", token, out string exp);
        //        //string fileName = "invoice_" + invoice.SerialNo + ".pdf";
        //        //string filePath = _settings.AttachmentSettings.Invoice;

        //        //File.WriteAllBytes(Path.Combine(filePath, fileName), res);

        //        //invoice.InvoiceFile = new List<InvoiceFile>();
        //        //invoice.InvoiceFile.Add(new InvoiceFile
        //        //{
        //        //    ServerIp = _utilities.GetServerIp(),
        //        //    FilePath = filePath,
        //        //    FileName = fileName,
        //        //    CreateDate = DateTime.Now,
        //        //    CreateUser = userLoan?.UserId,
        //        //    CreateUserName = userLoan?.UserName
        //        //});

        //        // Commented No need this as we are using Dev Express For PDF Generation//

        //        #endregion

        //        //Commission Calculation//

        //        invoice = await _commissionCalculator.CalculateCommission( userFunding, token, invoice);

        //        //Commission Calculation//

        //        await _unitOfWork.Invoice.AddAsync(invoice, token);
        //        await _unitOfWork.CompleteAsync(token);
        //    }
        //    catch (Exception ex)
        //    {
        //        Serilog.Log.Error(ex.ToString());
        //    }
        //}

        private async Task CreateInvoice(FundingResponse userFunding, ApprovementQueue userApprovmentQueue, UserLoan userLoan, CancellationToken token)
        {
            var oldInvoice = await _unitOfWork.Invoice.GetByRefIdAsync(userApprovmentQueue?.ReferenceId, token);

            if (oldInvoice != null)
                return;

            try
            {
                _unitOfWork.BeginTran();

                //        var serialNo = _utilities.GetNewReferenceId();
                //        //var url = string.Format("http://chart.apis.google.com/chart?cht=qr&chs={1}x{2}&chl={0}", serialNo, 100, 100);
                //        //WebResponse response = default(WebResponse);
                //        //Stream remoteStream = default(Stream);
                //        //StreamReader readStream = default(StreamReader);
                //        //WebRequest model = WebRequest.Create(url);
                //        //response = model.GetResponse();
                //        //remoteStream = response.GetResponseStream();
                //        //readStream = new StreamReader(remoteStream);
                //        //System.Drawing.Image img = System.Drawing.Image.FromStream(remoteStream);

                //        string QrCodePath = Path.Combine(_settings.AttachmentSettings.QrCode, "qrCode_" + serialNo + ".png");
                //        //img.Save(QrCodePath);
                //        //response.Close();
                //        //remoteStream.Close();
                //        //readStream.Close();

                var invoice = new Invoice
                {
                    CreateDate = DateTime.Now,
                    CreateUser = userLoan?.UserId,
                    CreateUserName = userLoan?.UserName,
                    ExternalId = userLoan?.ExternalId,
                    ProviderId = userApprovmentQueue.ProviderId,
                    ProviderName = userApprovmentQueue.ProviderName,
                    ReferenceId = userApprovmentQueue?.ReferenceId
                };

                await _unitOfWork.Invoice.AddAsync(invoice, token);
                await _unitOfWork.CompleteAsync(token);

                #region Commented Unuse Code for Invoice

                // Commented No need this as we are reading doing Commission calculation based on Commission Calculator Settings//

                //var data = new GenerateInvoiceInputDto
                //{
                //    CreationDate = DateTime.Now,
                //    ClientId = user.ClientId,
                //    SerialNo = invoice.SerialNo,
                //    ProductName = "Personal Loan",
                //    ProviderNameAr = provider.NameAr,
                //    ProviderNameEn = provider.NameEn,
                //    LoanAmount = userFunding.AdminFees,
                //    Address = provider.Address,
                //    CrNumber = provider.CrNumber,
                //    VatNumber = provider.VatNumber,
                //    QRCode = QrCodePath
                //};
                //data.Fees = (userLoan.LoanAmount * 15 / 100);
                //data.TotalAmount = data.Fees + userLoan.LoanAmount;
                // Commented No need this as we are reading doing Commission calculation based on Commission Calculator Settings//


                // Commented No need this as we are using Dev Express For PDF Generation//

                //var res = _PdfGeneration.GenerateFileFromPolicyData(data, "NQDIInvoice", token, out string exp);
                //string fileName = "invoice_" + invoice.SerialNo + ".pdf";
                //string filePath = _settings.AttachmentSettings.Invoice;

                //File.WriteAllBytes(Path.Combine(filePath, fileName), res);

                //invoice.InvoiceFile = new List<InvoiceFile>();
                //invoice.InvoiceFile.Add(new InvoiceFile
                //{
                //    ServerIp = _utilities.GetServerIp(),
                //    FilePath = filePath,
                //    FileName = fileName,
                //    CreateDate = DateTime.Now,
                //    CreateUser = userLoan?.UserId,
                //    CreateUserName = userLoan?.UserName
                //});

                // Commented No need this as we are using Dev Express For PDF Generation//

                #endregion

                invoice.SerialNo = $"P{invoice.Id:D8}";

                invoice.QRCode = Path.Combine(_settings.AttachmentSettings.QrCode, $"qrCode_{invoice.SerialNo}.png");

                //Commission Calculation//
                invoice = await _commissionCalculator.CalculateCommission(userFunding, token, invoice);

                await _unitOfWork.CompleteAsync(token);

                _unitOfWork.CommitTran();
            }
            catch (Exception ex)
            {
                _unitOfWork.RollbackTran();
                Serilog.Log.Error(ex, "Error creating invoice for ReferenceId: {ReferenceId}", userApprovmentQueue?.ReferenceId);
                throw;
            }
        }

        private async Task CreateSignedLoanContractAttachment(AddPersonLContractCommand request, UserLoan userLoan, CancellationToken token)
        {
            if (userLoan.IsContractSignedByNafith.HasValue && userLoan.IsContractSignedByNafith.Value &&
                request.input?.Attachmentfromfinanceprovider?.Count > 0)
            {
                userLoan.SignedLoanContractAttachment = new List<SignedLoanContractAttachment>();
                foreach (var item in request.input?.Attachmentfromfinanceprovider)
                {
                    var attach = SignedLoanContractAttachment.Create(request.input.ReferenceId, request.input.StatusDescription, item.AttachmentCode,
                        userLoan?.UserId, item.AttachmentNameAr, item.AttachmentNameEn);

                    attach.FileName = UploadfundingResponseFile(item, token);
                    if (string.IsNullOrEmpty(attach.FileName))
                    {
                        throw new AppException(ExceptionEnum.FailedToSavefundingResponse);
                    }
                    userLoan.SignedLoanContractAttachment.Add(attach);
                    await _unitOfWork.SignedLoanContractAttachment.AddAsync(attach, token);
                    await _unitOfWork.CompleteAsync(token);
                }
            }
        }

        private string UploadfundingResponseFile(AttachmentDto item, CancellationToken token)
        {
            if (item.AttachmentFile == null && item.AttachmentFileName != null)
            {
                using (MemoryStream ms = new MemoryStream())
                using (HttpClient client = new HttpClient())
                {
                    client.GetStreamAsync(item.AttachmentFileName).Result.CopyTo(ms);
                    item.AttachmentFile = ms.ToArray();
                }
            }
            if (item.AttachmentFile == null)
                return null;

            var attachName = _mediator.Send(new UploadFileByteCommand(item.AttachmentFile, item.AttachmentNameEn), token).Result;
            return attachName;
        }


    }
}