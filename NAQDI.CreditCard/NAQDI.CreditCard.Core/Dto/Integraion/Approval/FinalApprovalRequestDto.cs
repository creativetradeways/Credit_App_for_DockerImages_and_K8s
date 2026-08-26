using System.Collections.Generic;
using NAQDI.CreditCard.Core.Dto.Integraion.Funding;
using NAQDI.CreditCard.Core.Entities.CreditCard.Funding;

namespace NAQDI.CreditCard.Core.Dto.Integraion.Approval
{
    public class FinalApprovalRequestDto
    {       
        public string ReferenceId { get; set; }
        public string MobileNumber { set; get; }  
        public string Email { set; get; }
        public string ClientIBAN { set; get; }
        public string ClientFinanceProviderCode { set; get; }
        public List<FundingRequestAttachment> AttachmentToUploadByClients { get; set; }
        public string PostCode { get; set; }
        public string City { get; set; }
        public string Longitude { get; set; }
        public string BuildingNumber { get; set; }
        public string Latitude { get; set; }
        public string District { get; set; }
        public string District_L2 { get; set; }
        public string AdditionalNumber { get; set; }
        public string Street { get; set; } 
        public string City_L2 { get; set; }
        public string UnitNumber { get; set; }   
        public string Street_L2 { get; set; }

}
}
