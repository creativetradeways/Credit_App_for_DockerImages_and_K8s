using NAQDI.Core.Dto.Integraion.Funding;
using NAQDI.Core.Enum;
using System.Collections.Generic;

namespace NAQDI.Core.Dto.Inquiry.Output
{
    public class SubmitInquiryOutput
    {
        public string ExternalId { get; set; }
        public bool IsInitial { set; get; }
        public bool Status { set; get; }
        public int Remaining { set; get; }
        public SourceOfPropertyEnum SourceOfProperty { set; get; }
        public List<AqarDetailsOutput> AqarDetails { get; set; }

    }
}