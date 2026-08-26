using NAQDI.Core.Entities.Aqar;
using NAQDI.Core.Entities.Base;
using NAQDI.Core.Entities.PropertyLoan.Approval;
using NAQDI.Core.Entities.PropertyLoan.Inquiry;
using NAQDI.Core.Entities.PropertyLoan.Lookups;
using NAQDI.Core.Entities.PropertyLoan.Users;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.Core.Entities.PropertyLoan.Funding
{

    [Table(nameof(InitialFundingRequest))]
    public class InitialFundingRequest : Entity
    {
        public string ExternalId { set; get; }
        public string ReferenceId { get; set; }
        public string ProductTypes { get; set; }
        public int JobSector { set; get; }
        public string SimahReport { get; set; }

        public User User { set; get; }

        [ForeignKey(nameof(InquiryRequest))]
        public long InquiryRequestId { get; set; }
        public InquiryRequest InquiryRequest { get; set; }
    }
}
