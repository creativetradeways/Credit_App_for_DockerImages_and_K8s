using CREDIT.Core.Entities. Funding;
using CREDIT.Core.Entities. Lookups;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Core.Entities.Base;

namespace CREDIT.Core.Entities. Attachment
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
