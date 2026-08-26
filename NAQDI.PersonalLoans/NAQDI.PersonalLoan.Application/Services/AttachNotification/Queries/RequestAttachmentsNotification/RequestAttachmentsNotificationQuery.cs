using MediatR;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Notification.Input;
using CREDIT.Application.DTO.Dto.Notification.Output;

namespace CREDIT.PersonalLoan.Application.Services.AttachmentNotificationRequestC.Commands.RequestAttachmentsNotification
{
    public record RequestAttachmentsNotificationQuery(RequestAttachmentsInputDto input, int ProductTypeId) : IRequest<NotificationOutputDto>
    {
    }
}
