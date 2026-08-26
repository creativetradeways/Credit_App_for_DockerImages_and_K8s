using CREDIT.Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Application.DTO.Dto.Attachment.Input
{
    public class UploadFundingAttachmentInputDto
    {
        public AttachmentEnum AttachmentCode { set; get; }
        public string FileName { set; get; }
        public string ReferenceId { set; get; }
        public string ExternalId { set; get; }

        public int ProviderId { set; get; }

    }
}
