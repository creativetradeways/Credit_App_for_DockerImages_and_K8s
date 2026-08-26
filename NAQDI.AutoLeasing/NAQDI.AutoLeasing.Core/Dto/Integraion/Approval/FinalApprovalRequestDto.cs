using System.Collections.Generic;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Funding;

namespace NAQDI.AutoLeasing.Core.Dto.Integraion.Approval
{
    public class FinalApprovalRequestDto
    {

        public string ReferenceId { get; set; }
        public string MobileNumber { set; get; }  
        public string Email { set; get; }
        public List<FundingRequestAttachment> AttachmentToUploadByClient { get; set; }
        public string BuildingNumber { get; set; }
        public string Street { get; set; }
        public string District { get; set; }
        public string City { get; set; }
        public string PostCode { get; set; }
        public string AdditionalNumber { get; set; }
        public string UnitNumber { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string City_L2 { get; set; }
        public string Street_L2 { get; set; }
        public string District_L2 { get; set; }
    }
}
