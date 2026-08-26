using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Funding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups;
using NAQDI.AutoLeasing.Core.Entities.Base;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Attachment
{
    [Table(nameof(UserUploadedAttachment))]
    public class UserUploadedAttachment : FullAuditEntity
    {
        [ForeignKey(nameof(AttachmentFormat))]
        public int AttachmentFormatCode { set; get; }
        public AttachmentFormat AttachmentFormat { set; get; }

        [StringLength(50)]
        public string AttachmentName { set; get; }
        [StringLength(250)]
        public string AttachmentPath { set; get; } 
        public string ReferenceId { set; get; }
        [ForeignKey(nameof(AttachmentNotificationRequest))]
        public long? AttachmentNotificationRequestId { set; get; }
        public AttachmentNotificationRequest AttachmentNotificationRequest { set; get; }
    }

}
