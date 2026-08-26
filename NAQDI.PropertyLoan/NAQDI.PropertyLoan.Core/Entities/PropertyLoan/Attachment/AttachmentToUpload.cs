using NAQDI.Core.Entities.Base;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.Core.Entities.PropertyLoan.Attachment
{
    public class AttachmentToUpload : Entity
    {
        public DateTime CreateDate { get; set; }
        public int AttachmentCode { set; get; }
        public string AttachmntNameAr { set; get; }
        public string AttachmntNameEn { set; get; }

        [ForeignKey(nameof(AttachmentNotificationRequest))]
        public long AttachmentNotificationRequestId { set; get; }
        public AttachmentNotificationRequest AttachmentNotificationRequest { set; get; }
    }
}
