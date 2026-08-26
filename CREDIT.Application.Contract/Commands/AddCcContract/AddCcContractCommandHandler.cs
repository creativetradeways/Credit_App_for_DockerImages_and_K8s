using CREDIT.Application.Contract.Services.Interface;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Notification.Output;
using CREDIT.Core;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.CREDIT.Approval.Credit;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Logs.Logging;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.UnitOfWork;
using CREDIT.Infrastructure.File.UploadFileByte;
using CREDIT.Infrastructure.Service.Log;
using CREDIT.Integration.Application.Services.Interfaces;
using MediatR;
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

namespace CREDIT.CreditCard.Application.Services.FinalApprovalRequests.Commands.AddCcContract
{
    public class AddCcContractCommandHandler : IRequestHandler<AddCcContractCommand, NotificationOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUnitOfWorkLog _unitOfWorkLog;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;
        private readonly IUtilities _utilities;
        private readonly IFundingProviderFactory _fundingProviderFactory;
        private readonly ISmsNotification _smsProvider;
        private readonly IEmailNotification _emailSender;

        private readonly CREDIT.Integration.Core.UnitOfWork.IUnitOfWork _intgUnitofwork;
        private readonly IYakeenService _yakeenService;
        private readonly IMediator _mediator;
        private readonly IPdfGeneration _PdfGeneration;
        private readonly ICommissionCalculator _commissionCalculator;
        public AddCcContractCommandHandler(IUnitOfWork unitOfWork,
             GlobalInfo globalInfo,
             AppSettingsConfiguration settings,
             IUtilities utilities,
             IFundingProviderFactory fundingProviderFactory,
             ISmsNotification smsProvider,
             IEmailNotification emailSender,
             CREDIT.Integration.Core.UnitOfWork.IUnitOfWork intgUnitofwork,
             IYakeenService yakeenService,
             IUnitOfWorkLog unitOfWorkLog,
             IMediator mediator,
             IPdfGeneration pdfGeneration,
             ICommissionCalculator commissionCalculator
             )
        {
            this._unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _settings = settings;
            _utilities = utilities;
            _fundingProviderFactory = fundingProviderFactory;
            _smsProvider = smsProvider;
            _emailSender = emailSender;
            _intgUnitofwork = intgUnitofwork;
            _yakeenService = yakeenService;
            _unitOfWorkLog = unitOfWorkLog;
            _mediator = mediator;
            _PdfGeneration = pdfGeneration;
            _commissionCalculator = commissionCalculator;
        }

        public async Task<NotificationOutputDto> Handle(AddCcContractCommand request, CancellationToken token)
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

                var userApprovmentQueue = await _unitOfWork.ApprovementQueue.GetQueueItemByExternalId(userFunding.ExternalId, token);
                if (userApprovmentQueue is null)
                {
                    await SetError(log, output, "Reference Id Not Submitted", "ReferenceId", token);
                    return output;
                }

                var product = await _unitOfWork.UserCreditCard.GetCreditCardByReferenceId(request.input.ReferenceId, token);
                if (product is null)
                {
                    await SetError(log, output, "User don't have product", "ReferenceId", token);
                    return output;
                }


                product.IsContractSignedByNafith = request.input?.StatusCode == 1 ? true : false;
                await CreateSignedLoanContractAttachment(request, product, token);
                await CreateInvoice(userFunding, userApprovmentQueue, product, token);
                await CreateAgreement(request, userFunding, userApprovmentQueue, product, token);

                await _unitOfWork.CompleteAsync(token);
                output.StatusCode = 1;
                output.ReferenceId = request.input?.ReferenceId;
                log.SetError(output.StatusCode.ToString(), JsonConvert.SerializeObject(output.Errors));
                log.InnerException = "Success";

                await _mediator.Publish(new NqdiLogEvent
                {
                    Log = log
                }, token);

                //await _unitOfWorkLog.PrividerNotificationLog.AddAsync(log, token);
                //await _unitOfWorkLog.CompleteAsync(token);
                return output;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.ToString());
                log.InnerException = ex.ToString();
                await SetError(log, output, "Server Exception", "ReferenceId", token);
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
        private async Task CreateAgreement(AddCcContractCommand request, FundingResponse userFunding, ApprovementQueue userApprovmentQueue, UserCreditCard product, CancellationToken token)
        {
            Agreement oldAgreement = await _unitOfWork.Agreement.GetByRefIdAsync(userApprovmentQueue?.ReferenceId, token);
            if (oldAgreement != null)
                return;

            var agreement = Agreement.Create(product?.UserId, product?.UserName, product?.ExternalId, userApprovmentQueue.ProviderId,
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
                ProductName = "تمويل البطاقات الائتمانية",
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
                //ProductDesc = inquiry.PersonalLoansProduct.NameAr
            };
            var res = _PdfGeneration.GenerateFileFromPolicyData(data, "NQDIAgreement", token, out string exp);
            string fileName = "agreement_" + userFunding.ExternalId + "_" + data.ProductDesc + ".pdf";
            string filePath = _settings.AttachmentSettings.Agreement;
            System.IO.File.WriteAllBytes(Path.Combine(filePath, fileName), res);
            agreement.SetFileData(fileName, filePath);
            await _unitOfWork.Agreement.AddAsync(agreement, token);
            await _unitOfWork.CompleteAsync(token);
        }


        private async Task CreateInvoice(FundingResponse userFunding, ApprovementQueue userApprovmentQueue, UserCreditCard product, CancellationToken token)
        {
            Invoice oldInvoice = await _unitOfWork.Invoice.GetByRefIdAsync(userApprovmentQueue?.ReferenceId, token);
            if (oldInvoice != null)
                return;
            try
            {
                var serialNo = _utilities.GetNewReferenceId();
                //var url = string.Format("http://chart.apis.google.com/chart?cht=qr&chs={1}x{2}&chl={0}", serialNo, 100, 100);
                //WebResponse response = default(WebResponse);
                //Stream remoteStream = default(Stream);
                //StreamReader readStream = default(StreamReader);
                //WebRequest req = WebRequest.Create(url);
                //response = req.GetResponse();
                //remoteStream = response.GetResponseStream();
                //readStream = new StreamReader(remoteStream);
                //System.Drawing.Image img = System.Drawing.Image.FromStream(remoteStream);

                string QrCodePath = Path.Combine(_settings.AttachmentSettings.QrCode, "qrCode_" + serialNo + ".png");
                //img.Save(QrCodePath);
                //response.Close();
                //remoteStream.Close();
                //readStream.Close();

                var invoice = new Invoice
                {
                    CreateDate = DateTime.Now,
                    CreateUser = product.UserId,
                    CreateUserName = product?.UserName,
                    ExternalId = product?.ExternalId,
                    ProviderId = userApprovmentQueue.ProviderId,
                    ProviderName = userApprovmentQueue.ProviderName,
                    ReferenceId = userApprovmentQueue?.ReferenceId,
                    SerialNo = serialNo,
                    QRCode = QrCodePath
                };

                var user = await _unitOfWork.User.GetByIdAsync(userApprovmentQueue?.CreateUser, token);
                var provider = await _unitOfWork.Provider.GetById(userApprovmentQueue.ProviderId, token);

                #region Commented unuseful Codes

                // Commented No need this as we are reading doing Commission calculation based on Commission Calculator Settings//

                //GenerateInvoiceInputDto data = new GenerateInvoiceInputDto
                //{
                //    CreationDate = DateTime.Now,
                //    ClientId = user.ClientId,
                //    SerialNo = invoice.SerialNo,
                //    ProductName = "Personal Loan",
                //    ProviderNameAr = provider.NameAr,
                //    ProviderNameEn = provider.NameEn,
                //    LoanAmount = userFunding.CreditCardFees.FirstOrDefault(x => x.FeesTypeId == 1).FeesValue,
                //    Address = provider.Address,
                //    CrNumber = provider.CrNumber,
                //    VatNumber = provider.VatNumber,
                //    QRCode = QrCodePath
                //};
                //data.Fees = (data.LoanAmount * 15 / 100);
                //data.TotalAmount = data.Fees + data.LoanAmount;

                // Commented No need this as we are reading doing Commission calculation based on Commission Calculator Settings//


                // Commented No need this as we are using Dev Express For PDF Generation//

                //var res = _PdfGeneration.GenerateFileFromPolicyData(data, "NQDIInvoice", token, out string exp);
                //string fileName = "invoice_" + invoice.SerialNo + ".pdf";
                //string filePath = _settings.AttachmentSettings.Invoice;

                //System.IO.File.WriteAllBytes(Path.Combine(filePath, fileName), res);

                //invoice.InvoiceFile = new List<InvoiceFile>();
                //invoice.InvoiceFile.Add(new InvoiceFile
                //{
                //    ServerIp = _utilities.GetServerIp(),
                //    FilePath = filePath,
                //    FileName = fileName,
                //    CreateDate = DateTime.Now,
                //    CreateUser = product?.UserId,
                //    CreateUserName = product?.UserName
                //});

                // Commented No need this as we are using Dev Express For PDF Generation//

                #endregion


                //Commission Calculation//

                invoice = await _commissionCalculator.CalculateCommission(userFunding, token, invoice);

                //Commission Calculation//

                await _unitOfWork.Invoice.AddAsync(invoice, token);
                await _unitOfWork.CompleteAsync(token);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
            }
        }

        private async Task CreateSignedLoanContractAttachment(AddCcContractCommand request, UserCreditCard product, CancellationToken token)
        {
            if (product.IsContractSignedByNafith.HasValue && product.IsContractSignedByNafith.Value
                && request.input?.Attachmentfromfinanceprovider?.Count > 0)
            {

                product.SignedLoanContractAttachment = new List<SignedLoanContractAttachment>();

                foreach (var item in request.input?.Attachmentfromfinanceprovider)
                {
                    var attach = SignedLoanContractAttachment.Create(request.input.ReferenceId, request.input.StatusDescription, item.AttachmentCode,
                        product?.UserId, item.AttachmentNameAr, item.AttachmentNameEn);

                    attach.FileName = UploadfundingResponseFile(item);
                    if (string.IsNullOrEmpty(attach.FileName))
                    {
                        throw new AppException(ExceptionEnum.FailedToSavefundingResponse);
                    }
                    product.SignedLoanContractAttachment.Add(attach);
                    await _unitOfWork.SignedLoanContractAttachment.AddAsync(attach, token);
                    await _unitOfWork.CompleteAsync(token);
                }
            }
        }

        private string UploadfundingResponseFile(AttachmentDto item)
        {
            if (item.AttachmentFile == null && item.AttachmentFileName != null)
            {
                using (var webClient = new WebClient())
                {
                    item.AttachmentFile = webClient.DownloadData(item.AttachmentFileName);
                }
            }
            if (item.AttachmentFile == null)
                return null;

            var attachName = _mediator.Send(new UploadFileByteCommand(item.AttachmentFile, item.AttachmentNameEn)).Result;
            return attachName;
        }


    }
}
