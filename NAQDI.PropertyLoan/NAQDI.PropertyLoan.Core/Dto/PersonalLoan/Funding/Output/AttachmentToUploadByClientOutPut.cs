using NAQDI.Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.Core.Dto.Funding.Output
{
    public class AttachmentToUploadByClientOutPut
    {
        public AttachmentEnum? AttachmentCode { get; set; }
        public string? AttachmntNameAr { get; set; }
        public string? AttachmntNameEn { get; set; }
    }
}
