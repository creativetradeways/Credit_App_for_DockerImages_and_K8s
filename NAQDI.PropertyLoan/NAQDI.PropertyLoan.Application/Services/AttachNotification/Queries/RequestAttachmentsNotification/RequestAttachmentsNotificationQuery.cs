using MediatR;
using CREDIT.Application.DTO.Dto.Notification.Input;
using CREDIT.Application.DTO.Dto.Notification.Output;

namespace CREDIT.PropertyLoan.Application.Services.AttachmentNotificationRequestC.Commands.RequestAttachmentsNotification
{
    public record RequestAttachmentsNotificationQuery(RequestAttachmentsInputDto input, int ProductTypeId) : IRequest<NotificationOutputDto>
    {
    }
}
