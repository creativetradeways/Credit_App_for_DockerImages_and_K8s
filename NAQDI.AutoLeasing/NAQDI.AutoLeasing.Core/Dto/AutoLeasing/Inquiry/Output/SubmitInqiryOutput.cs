using System.Collections.Generic;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Inquiry.Output
{
    public class SubmitInquiryOutput
    {
        public string ExternalId { get; set; }
        public bool IsInitial { set; get; }
        public bool Status { set; get; }
        public int Remaining { set; get; }
        public List<VehicleDetailOutput> VehicleDetails { set; get; }
        public bool IsSayarahData { get; set; }
    }
}
