using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Application.DTO.Dto.Attachment.Input
{
    public class UploadAttachmentInputDto
    {
        public long AttachmentNotificationRequestId { set; get; } 
        public int AttachmentCode { set; get; }
        public string FileName{ set; get; }
    }
}
