using MediatR;
using CREDIT.Application.DTO.Dto.Profile.Output;
using CREDIT.Auth.Application.Services.Ticket.Queries.SentToUser;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Attachment;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Notification.Output;

namespace CREDIT.PersonalLoan.Application.Services.AttachmentNotificationRequestC.Commands.RequestAttachmentsNotification
{ 
    public class RequestAttachmentsNotificationQueryHandler : IRequestHandler<RequestAttachmentsNotificationQuery, NotificationOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;

        public RequestAttachmentsNotificationQueryHandler(IUnitOfWork unitOfWork, IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _mediator = mediator;
        }

        public async Task<NotificationOutputDto> Handle(RequestAttachmentsNotificationQuery request, CancellationToken token)
        {
            NotificationOutputDto output = new NotificationOutputDto { ReferenceId = request.input?.ReferenceId };
            if (request.input == null)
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
            var funding = await _unitOfWork.FundingResponse.GetFunding(request.input.ReferenceId, request.ProductTypeId, token);
            if (funding == null)
            {
                output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Failure;
                output.Errors = new List<ErrorDto> {
                    new ErrorDto {
                        Code = CREDIT.Core.Enum.ErrorCodeEnum.IncorrectDataMissing.ToString() ,
                        Field="ReferenceId" ,
                        Message="ReferenceId not valid" } };
                return output;
            }
            var attachmentRequest = Mapper.MapperObject.Mapper.Map<AttachmentNotificationRequest>(request.input);
            await _unitOfWork.AttachmentNotificationRequest.AddAsync(attachmentRequest, token);
            await _unitOfWork.CompleteAsync(token);
            var funding_Request = await _unitOfWork.FundingRequest.GetByIdAsync(funding.FundingRequestId, token);


            var user = await _unitOfWork.User.GetFirstOrDefault(funding_Request.ClientId, token);
            if (user != null)
            {
                string names_en = "";
                string names_ar = "";
                foreach (var item in request.input.AttachmentToUploadByClient)
                {
                    names_en += " " + item.AttachmentNameEn;
                    names_ar += " " + item.AttachmentNameEn;
                }
                string msg_ar = $"عزيزي، لإكمال طلبت للمنتج التمويلي {names_ar} نأمل إرفاق المستندات التالية ";
                string msg_en = $"Dear to complete your finance application, please attach the following files: {names_en} ";


                await _mediator.Send(new SentToUserQuery(msg_ar, msg_en, user.Id,
                    Notification_Type.AttachmentNotification.GetHashCode(), attachmentRequest.Id.ToString(), "Upload Attachment"), token);
            }

            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Success;
            return output;

        }
    }
}
