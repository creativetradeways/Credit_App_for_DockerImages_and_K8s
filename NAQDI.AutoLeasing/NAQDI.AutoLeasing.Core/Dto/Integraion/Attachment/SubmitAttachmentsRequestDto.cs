using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Dto.Integraion.Attachment
{
    public class SubmitAttachmentsRequestDto
    {
        public string ReferenceId { get; set; }
        public List<AttachmentToUploadByClient> AttachmentToUploadByClient  { get; set; }

    }

    public class AttachmentToUploadByClient
    {
        public int AttachmentCode { set; get; }
        public string AttachmentFileUrl { set; get; }
        public int AttachmentFormatCode { set; get; }

    }
}
