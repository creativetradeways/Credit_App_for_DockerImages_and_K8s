using NAQDI.AutoLeasing.Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Funding.Output
{
    public class AttachmentToUploadByClientOutPut
    {
        public AttachmentEnum? AttachmentCode { get; set; }
        public string? AttachmentNameAr { get; set; }
        public string? AttachmentNameEn { get; set; }
    }
}
