using CREDIT.Core.Entities.Base;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities. Attachment
{
    public class AttachmentToUpload : Entity
    {
        public DateTime CreateDate { get; set; }
        public int AttachmentCode { set; get; }
        public string AttachmentNameAr { set; get; }
        public string AttachmentNameEn { set; get; }

        [ForeignKey(nameof(AttachmentNotificationRequest))]
        public long AttachmentNotificationRequestId { set; get; }
        public AttachmentNotificationRequest AttachmentNotificationRequest { set; get; }
    }
}
