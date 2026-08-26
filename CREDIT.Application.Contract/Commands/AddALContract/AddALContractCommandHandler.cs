using CREDIT.Application.Contract.Services.Interface;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Notification.Output;
using CREDIT.Core;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.CREDIT.Approval.Vehicle;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Logs.Logging;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.UnitOfWork;
using CREDIT.Infrastructure.File.UploadFileByte;
using CREDIT.Infrastructure.Service.Log;
using MediatR;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;
using IUtilities = CREDIT.Core.Helpers.IUtilities;

namespace CREDIT.AutoLeasing.Application.Services.FinalApprovalRequests.Commands.AddALContract
{
    public class AddALContractCommandHandler : IRequestHandler<AddALContractCommand, NotificationOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork; 
        private readonly AppSettingsConfiguration _settings;
        private readonly IUtilities _utilities; 
        private readonly CREDIT.Integration.Core.UnitOfWork.IUnitOfWork _intgUnitofwork;
        private readonly IMediator _mediator;
        private readonly IPdfGeneration _PdfGeneration;
        private readonly ICommissionCalculator _commissionCalculator;

        public AddALContractCommandHandler(IUnitOfWork unitOfWork,
             AppSettingsConfiguration settings,
             IUtilities utilities,
             CREDIT.Integration.Core.UnitOfWork.IUnitOfWork intgUnitofwork,
             IMediator mediator,
             IPdfGeneration pdfGeneration,
             ICommissionCalculator commissionCalculator)
        {
            this._unitOfWork = unitOfWork;
            _settings = settings;
            _utilities = utilities;
            _intgUnitofwork = intgUnitofwork;
            _mediator = mediator;
            _PdfGeneration = pdfGeneration;
            _commissionCalculator = commissionCalculator;
        }

        public async Task<NotificationOutputDto> Handle(AddALContractCommand request, CancellationToken token)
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
                    await SetError(log, output, "Reference Id is null", "Request", token);
                    return output;
                }

                var userFunding = await _unitOfWork.FundingResponse.GetFunding(request.input.ReferenceId, request.ProductTypeId, token);
                if (userFunding is null)
                {
                    await SetError(log, output, "Reference Id Not valid", "Request", token);
                    return output;
                }

                var userApprovmentQueue = await _unitOfWork.ApprovementQueue.GetQueueItemByExternalId(userFunding.ExternalId, token);
                if (userApprovmentQueue is null)
                {
                    await SetError(log, output, "Reference Id Not Submitted", "Request", token);
                    return output;
                }

                var product = await _unitOfWork.UserVehcile.GetUserVehcileByReferenceId(request.input.ReferenceId, token);
                if (product is null)
                {
                    await SetError(log, output, "User don't have product", "Request", token);
                    return output;
                }


                product.IsContractSignedByNafith = request.input?.StatusCode == 1 ? true : false;
                await CreateSignedLoanContractAttachment(request, product, token);
                await CreateInvoice(userApprovmentQueue, product, token, userFunding);
                await CreateAgreement(request, userFunding, userApprovmentQueue, product, token);

                await _unitOfWork.CompleteAsync(token);
                output.StatusCode = 1;
                output.ReferenceId = request.input?.ReferenceId;
                log.SetError(output.StatusCode.ToString(), JsonConvert.SerializeObject(output.Errors));
                Serilog.Log.Error(JsonConvert.SerializeObject(output.Errors));

                log.InnerException = "Success";
                //await _unitOfWorkLog.PrividerNotificationLog.AddAsync(log, token);
                // await _unitOfWorkLog.CompleteAsync(token);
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
                await SetError(log, output, "Server Exception: "+ex.ToString(), "ReferenceId", token);
                return output;
            }
        }

        private async Task SetError(PrividerNotificationLog log, NotificationOutputDto output, string message, string field, CancellationToken token)
        {
            output.StatusCode = 0;
            output.Errors = new List<ErrorDto> {
                    new ErrorDto {
                        Code = ErrorCodeEnum.IncorrectDataMissing.ToString() ,
                        Field= field ,
                        Message= message } };
            log.SetError(output.StatusCode.ToString(), JsonConvert.SerializeObject(output.Errors));
            Serilog.Log.Error(JsonConvert.SerializeObject(output.Errors));
            //await _mediator.Publish(log, token);
			await _mediator.Publish(new NqdiLogEvent
			{
				Log = log
			}, token);
			//await _unitOfWorkLog.PrividerNotificationLog.AddAsync(log, token);
			//await _unitOfWorkLog.CompleteAsync(token);
		}

        private async Task CreateAgreement(AddALContractCommand request, FundingResponse userFunding, ApprovementQueue userApprovmentQueue, UserVehcile product, CancellationToken token)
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
                ProductName = "تمويل السيارات",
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
                //ProductDesc = inquiry.c.NameAr
            };
            var res = _PdfGeneration.GenerateFileFromPolicyData(data, "NQDIAgreement", token, out string exp);
            string fileName = "agreement_" + userFunding.ExternalId + "_" + data.ProductDesc + ".pdf";
            string filePath = _settings.AttachmentSettings.Agreement;
            System.IO.File.WriteAllBytes(Path.Combine(filePath, fileName), res);
            agreement.SetFileData(fileName, filePath);
            await _unitOfWork.Agreement.AddAsync(agreement, token);
            await _unitOfWork.CompleteAsync(token);
        }

        private async Task CreateSignedLoanContractAttachment(AddALContractCommand request, UserVehcile product, CancellationToken token)
        {
            if (product.IsContractSignedByNafith.HasValue && product.IsContractSignedByNafith.Value &&
                                request.input?.Attachmentfromfinanceprovider?.Count > 0)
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

        private async Task CreateInvoice(ApprovementQueue userApprovmentQueue, UserVehcile product, CancellationToken token, FundingResponse userFunding)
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
                //    ProductName = "AutoLeasing",
                //    ProviderNameAr = provider.NameAr,
                //    ProviderNameEn = provider.NameEn,
                //    //LoanAmount = userFunding.f.FirstOrDefault(x => x.FeesTypeId == 1).FeesValue,
                //    Address = provider.Address,
                //    CrNumber = provider.CrNumber,
                //    VatNumber = provider.VatNumber,
                //    QRCode = QrCodePath
                //};
                //data.Fees = (data.LoanAmount * 15 / 100);
                //data.TotalAmount = data.Fees + data.LoanAmount;

                // Commented No need this as we are reading doing Commission calculation based on Commission Calculator Settings//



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

                #endregion

                // Commission Calculation//
                invoice = await _commissionCalculator.CalculateCommission(userFunding, token, invoice);
                await _unitOfWork.Invoice.AddAsync(invoice, token);
                await _unitOfWork.CompleteAsync(token);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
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
