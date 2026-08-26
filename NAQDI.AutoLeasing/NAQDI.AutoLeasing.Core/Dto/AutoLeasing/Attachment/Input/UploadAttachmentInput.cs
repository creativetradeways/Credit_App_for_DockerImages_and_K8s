using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Attachment.Input
{
    public class UploadAttachmentInput
    {
        public long AttachmentNotificationRequestId { set; get; } 
        public int AttachmentCode { set; get; }
        public string FileName{ set; get; }
    }
}
