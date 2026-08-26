
using NAQDI.AutoLeasing.Core.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Attachment
{
    public class AttachmentNotificationRequest : Entity
    {
        public DateTime CreateDate { get; set; }
        public string ReferenceId { set; get; }
        public ICollection<AttachmentToUpload> AttachmentToUploadByClient { set; get; } 
    }
}
