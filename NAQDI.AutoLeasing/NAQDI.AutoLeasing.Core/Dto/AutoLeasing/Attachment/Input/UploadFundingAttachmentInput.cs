
using NAQDI.AutoLeasing.Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Attachment.Input
{
    public class UploadFundingAttachmentInput
    {
        public AttachmentEnum AttachmentCode { set; get; }
        public string FileName { set; get; }
        public string ReferenceId { set; get; }
        public string ExternalId { set; get; }

        public int ProviderId { set; get; }

    }
}
