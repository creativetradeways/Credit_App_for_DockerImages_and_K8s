using CREDIT.Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Dto. Funding.Output
{
    public class AttachmentToUploadByClientOutPut
    {
        public AttachmentEnum? AttachmentCode { get; set; }
        public string? AttachmentNameAr { get; set; }
        public string? AttachmentNameEn { get; set; }
    }
}
