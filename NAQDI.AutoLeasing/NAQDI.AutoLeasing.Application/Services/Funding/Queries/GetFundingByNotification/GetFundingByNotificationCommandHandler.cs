using MediatR;
using CREDIT.AutoLeasing.Application.Services.UseCases;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Infrastructure.File.UploadFileByte;
using CREDIT.Auth.Application.Services.Ticket.Queries.SentToUser;
using CREDIT.Application.DTO.Dto.Notification.Output;

namespace CREDIT.AutoLeasing.Application.Services.Funding.Queries
{
    public class GetFundingByNotificationCommandHandler : IRequestHandler<GetFundingByNotificationCommand, NotificationOutputDto >
    {
        private readonly IUnitOfWork _unitOfWork; 
        private readonly IMediator _mediator;
        private readonly GlobalInfo _globalInfo;
        public GetFundingByNotificationCommandHandler(
            IUnitOfWork unitOfWork, 
            IMediator mediator,
            GlobalInfo globalInfo)
        {
            _unitOfWork = unitOfWork; 
            _mediator = mediator;
            _globalInfo = globalInfo;
        }
        public async Task<NotificationOutputDto> Handle(GetFundingByNotificationCommand request, CancellationToken token)
        {
            var output = new NotificationOutputDto();

            if (request.input is null)
            {
                output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
                output.Errors = new List<ErrorDto> {
                    new ErrorDto {
                        Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
                        Field="Request" ,
                        Message="Request message is null" } };
                return output;
            }

            if (string.IsNullOrEmpty(request.input.ReferenceId))
            {
                output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
                output.Errors = new List<ErrorDto> {
                    new ErrorDto {
                        Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
                        Field="ReferenceId" ,
                        Message="ReferenceId is null" } };
                return output;
            }

            if (string.IsNullOrEmpty(request.input.QuotationNo))
            {
                output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
                output.Errors = new List<ErrorDto> {
                    new ErrorDto {
                        Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
                        Field="QuotationNo" ,
                        Message="QuotationNo is null" } };
                return output;
            }



            if (request.input.QuotationExpiryDate == null)
            {
                output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
                output.Errors = new List<ErrorDto> {
                    new ErrorDto {
                        Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
                        Field="QuotationExpiryDate" ,
                        Message="QuotationExpiryDate is null" } };
                return output;
            }

            if (request.input.LoanStartDate == null)
            {
                output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
                output.Errors = new List<ErrorDto> {
                    new ErrorDto {
                        Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
                        Field="LoanStartDate" ,
                        Message="LoanStartDate is null" } };
                return output;
            }

            if (request.input.LoanEndDate == null)
            {
                output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
                output.Errors = new List<ErrorDto> {
                    new ErrorDto {
                        Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
                        Field="LoanEndDate" ,
                        Message="LoanEndDate is null" } };
                return output;
            }



            var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(request.input.ReferenceId, request.ProductTypeId, token);
            if (fundingResponse == null)
            {
                output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
                output.Errors = new List<ErrorDto> {
                    new ErrorDto {
                        Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
                        Field="ReferenceId" ,
                        Message="ReferenceId is not valid" } };
                return output;
            }

            Mapper.MapperObject.Mapper.Map(request.input, fundingResponse);
            if (request.input.Attachmentfromfinanceprovider.Any())
            {
                fundingResponse.Attachmentfromfinanceprovider = new List<FundingResponseAttachment>();
                foreach (var item in request.input.Attachmentfromfinanceprovider)
                {
                    var attach = new FundingResponseAttachment
                    {
                        AttachmentCode = item.AttachmentCode,
                        CreateUser = _globalInfo.UserId,
                        CreateDate = DateTime.Now,
                        AttachmentType = FromAttachmentTypeEnum.FromProvider
                    };
                    attach.AttachmentName = UploadfundingResponseFile(item);
                    if (string.IsNullOrEmpty(attach.AttachmentName))
                    {
                        throw new AppException(ExceptionEnum.FailedToSavefundingResponse);
                    }
                    fundingResponse.Attachmentfromfinanceprovider.Add(attach);
                }
            }
            if (request.input.AttachmentToUploadByClient.Any())
            {
                fundingResponse.AttachmentToUploadByClient = new List<RequestedProviderAttachment>();
                foreach (var item in request.input.AttachmentToUploadByClient)
                {
                    var attach = RequestedProviderAttachment.Create(Convert.ToInt32(fundingResponse.ProviderId), item.AttachmentCode.Value, _globalInfo.UserId,
                        item.AttachmentNameAr, item.AttachmentNameEn, fundingResponse?.ExternalId, fundingResponse?.ReferenceId);

                    fundingResponse.AttachmentToUploadByClient.Add(attach);
                }
            }

            await _unitOfWork.CompleteAsync(token);

            string msg_ar = $"  عزيزي، لقد تلقيت عروض تمويلية جديدة لطلبك تمويل سيارة رقم {fundingResponse.ReferenceId}، انقر هنا للأطلاع عليها. ";
            string msg_en = $"Dear you have received new finance quotations for your Autoleasing Loan #Request_number {fundingResponse.ReferenceId}, click here to see your quotations";

            await _mediator.Send(new SentToUserQuery(msg_ar, msg_en, fundingResponse.CreateUser, Notification_Type.QuotationNotification.GetHashCode()), token);
            return output;
        }

        private string UploadfundingResponseFile(AttachmentDto item)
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

            var attachName =  _mediator.Send(new UploadFileByteCommand(item.AttachmentFile, item.AttachmentNameEn)).Result;
            return attachName;
        }

    }
}
