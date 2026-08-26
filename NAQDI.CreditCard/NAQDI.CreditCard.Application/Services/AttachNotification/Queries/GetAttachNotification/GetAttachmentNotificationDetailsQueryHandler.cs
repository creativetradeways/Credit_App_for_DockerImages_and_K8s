using CREDIT.Core;
using CREDIT.Core.Dto.Integraion.Attachment;
using CREDIT.Core.Entities.Attachment;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AttachmentToUploadByClient = CREDIT.Core.Dto.Integraion.Attachment.AttachmentToUploadByClient;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;
using System.Threading;
using CREDIT.Integration.Application.Services.Interfaces;

using IEmailNotification = CREDIT.Core.Notifications.IEmailNotification;
using MediatR;
using CREDIT.Application.DTO.Dto.Profile.Output;

namespace CREDIT.CreditCard.Application.Services.AttachmentNotificationRequestC.Commands.GetAttachmentNotificationDetails
{
    public class GetAttachmentNotificationDetailsQueryHandler : IRequestHandler<GetAttachmentNotificationDetailsQuery, List<GetAttachmentNotificationOutputDto>>
    {
        private readonly IUnitOfWork _unitOfWork; 
        public GetAttachmentNotificationDetailsQueryHandler(IUnitOfWork unitOfWork )
        {
            _unitOfWork = unitOfWork;
        
        }

        public async Task<List<GetAttachmentNotificationOutputDto>> Handle(GetAttachmentNotificationDetailsQuery request, CancellationToken token)
        {
            var output = new GetAttachmentNotificationOutputDto();
            var notification = await _unitOfWork.AttachmentNotificationRequest.GetByIdAsync(request.input.Id.Value, token);
            if (notification == null)
            {
                throw new AppException(ExceptionEnum.ItemNotFound);
            }
            var attachmnetToUpload = await _unitOfWork.AttachmentToUpload.GetAttachmentToUploadByNotificationId(notification.Id, token);
            if (attachmnetToUpload == null)
            {
                throw new AppException(ExceptionEnum.ItemNotFound);
            }
            return Mapper.MapperObject.Mapper.Map<List<GetAttachmentNotificationOutputDto>>(attachmnetToUpload);
        }
    }
}
