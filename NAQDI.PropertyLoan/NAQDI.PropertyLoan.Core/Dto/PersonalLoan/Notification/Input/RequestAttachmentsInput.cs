using System.Collections.Generic;

namespace NAQDI.Core.Dto.Notification.Input
{
    public class RequestAttachmentsInput
    {
        public string ReferenceId { set; get; }
        public List<AttachmentToUploadByClient> AttachmentToUploadByClient { set; get; }
    }
    public class AttachmentToUploadByClient
    {
        public int AttachmentCode { set; get;}
        public string AttachmntNameAr { set; get; }
        public string AttachmntNameEn { set; get; }

    }
}
