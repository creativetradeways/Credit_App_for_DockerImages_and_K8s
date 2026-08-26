using MediatR;
using CREDIT.Auth.Application.Services.Ticket.Queries.SentToUser;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Attachment;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Enum;
using CREDIT.Core.UnitOfWork;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Notification.Output;

namespace CREDIT.PropertyLoan.Application.Services.AttachmentNotificationRequestC.Commands.RequestAttachmentsNotification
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


            var user = await _unitOfWork.User.GetFirstOrDefault(funding.CreateUser, token);
            if (user != null)
            {

                await _mediator.Send(new SentToUserQuery("Finance Provider Requested attachments, Please Upload this Attachmnets", user.Id,
                    Notification_Type.AttachmentNotification.GetHashCode().ToString(), (int)attachmentRequest.Id, "Upload Attachment"), token);
            }

            output.StatusCode = (int)CREDIT.Core.Enum.StatusCodeEnum.Success;
            return output;

        }
    }
}
