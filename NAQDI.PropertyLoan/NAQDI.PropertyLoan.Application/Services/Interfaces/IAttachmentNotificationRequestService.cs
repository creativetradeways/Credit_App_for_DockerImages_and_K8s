//using System.Collections.Generic;
//using System.Threading;
//using System.Threading.Tasks;
//using CREDIT.Application.DTO.Dto.CREDIT.Attachment.Input;
//using CREDIT.Application.DTO.Dto.CREDIT.Notification.Input;
//using CREDIT.Application.DTO.Dto.CREDIT.Notification.Output;
//using CREDIT.Application.DTO.Dto.CREDIT.Profile.Input;
//using CREDIT.Application.DTO.Dto.CREDIT.Profile.Output;
//using CREDIT.Core.Dto.Attachment.Output;

//namespace CREDIT.PropertyLoan.Application.Services.UseCases
//{
//    public interface IAttachmentNotificationRequestService
//    {
//        public Task<NotificationOutputDto> RequestAttachmentsNotification(RequestAttachmentsInputDto input , int productTypeId, CancellationToken token);
//        public Task<List<GetAttachmentNotificationOutputDto>> GetAttachmentNotificationDetails(GetAttachmentNotificationInputDto input, CancellationToken token);
//        public Task<UploadAttachmentOutputDto> UploadAttachment(List<UploadAttachmentInputDto> input , int productTypeId, CancellationToken token);
//    }
//}
