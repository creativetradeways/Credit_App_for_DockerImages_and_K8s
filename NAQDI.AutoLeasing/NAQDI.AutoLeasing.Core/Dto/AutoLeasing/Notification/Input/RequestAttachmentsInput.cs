using System.Collections.Generic;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Notification.Input
{
    public class RequestAttachmentsInput
    {
        public string ReferenceId { set; get; }
        public List<AttachmentToUploadByClient> AttachmentToUploadByClient { set; get; }
    }
    public class AttachmentToUploadByClient
    {
        public int AttachmentCode { set; get;}
        public string AttachmentNameAr { set; get; }
        public string AttachmentNameEn { set; get; }

    }
}
