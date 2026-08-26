using System.Collections.Generic;

namespace CREDIT.Application.DTO.Dto.Notification.Input
{
    public class RequestAttachmentsInputDto
    {
        public string ReferenceId { set; get; }
        public List<AttachmentToUploadByClientDto> AttachmentToUploadByClient { set; get; }
    }
}
