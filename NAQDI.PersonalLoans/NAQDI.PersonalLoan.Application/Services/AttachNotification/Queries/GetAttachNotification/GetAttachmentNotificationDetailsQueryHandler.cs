using MediatR;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;
using CREDIT.Application.DTO.Dto.Profile.Output;

namespace CREDIT.PersonalLoan.Application.Services.AttachmentNotificationRequestC.Commands.GetAttachmentNotificationDetails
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
