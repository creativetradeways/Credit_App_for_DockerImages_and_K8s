using MediatR;
using CREDIT.Auth.Application.Services.Ticket.Queries.SentToUser;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.PersonalLoan.Application.Services.UseCases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Infrastructure.File.UploadFileByte;
using CREDIT.Application.DTO.Dto.Notification.Output;

namespace CREDIT.PersonalLoan.Application.Services.Funding.Queries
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

            if (string.IsNullOrEmpty(request.input.ReferenceId))
                throw new AppException(ExceptionEnum.ReferenceIdNotValid);

            if (string.IsNullOrEmpty(request.input.QuotationNo))
                throw new AppException(ExceptionEnum.QuotationNoNotValid);

            if (request.input.QuotationExpiryDate == null || request.input.QuotationExpiryDate == DateTime.MinValue)
                throw new AppException(ExceptionEnum.QuotationExpiryDateNotValid);

            if (request.input.LoanStartDate == null || request.input.LoanStartDate == DateTime.MinValue)
                throw new AppException(ExceptionEnum.LoanStartDateNotValid);

            if (request.input.LoanEndDate == null || request.input.LoanEndDate == DateTime.MinValue)
                throw new AppException(ExceptionEnum.LoanEndDateNotValid);

            var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(request.input.ReferenceId, request.ProductTypeId, token);
            if (fundingResponse == null)
                throw new AppException(ExceptionEnum.ReferenceIdNotValid);

            User user = await _unitOfWork.User.GetFirstOrDefault(fundingResponse.CreateUser, token);
            if (user is null)
                throw new AppException(ExceptionEnum.UserNotFound);

            fundingResponse = Mapper.MapperObject.Mapper.Map<FundingResponse>(request.input);
            fundingResponse.CreateUser = user.Id;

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
                    attach.AttachmentName = UploadfundingResponseFile(item, token);
                    if (string.IsNullOrEmpty(attach.AttachmentName))
                    {
                        throw new AppException(ExceptionEnum.FailedToSavefundingResponse);
                    }
                    fundingResponse.Attachmentfromfinanceprovider.Add(attach);
                }
            }
            //requested files to upload from client, but provider will send to naqdi files codes which provider needs.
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

            await _unitOfWork.FundingResponse.AddAsync(fundingResponse, token);
            await _unitOfWork.CompleteAsync(token);

            //output.Success = true;
            // will notify user in his profile.
            string message_Ar = $"  عزيزي، لقد تلقيت عروض تمويلية جديدة لطلبك التمويل الشخصى رقم {fundingResponse.ReferenceId}، انقر هنا للأطلاع عليها. ";
            string message_en = $"Dear you have received new finance quotations for your Personal Loan #Request_number {fundingResponse.ReferenceId}, click here to see your quotations";
            await _mediator.Send(new SentToUserQuery(message_Ar, message_en, user.Id, Notification_Type.QuotationNotification.GetHashCode()), token);
            return output;
        }
        protected virtual string UploadfundingResponseFile(AttachmentDto item, CancellationToken token)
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

            var attachName =   _mediator.Send(new UploadFileByteCommand(item.AttachmentFile, item.AttachmentNameEn), token).Result;
            return attachName;
        }

    }
}
