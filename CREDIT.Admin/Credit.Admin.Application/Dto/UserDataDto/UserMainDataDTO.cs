using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Integration.Application.Services.Yakeen;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using CREDIT.Integration.Core.Entities.Integeration.Simah;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Credit.Admin.Application.Dto.UserDataDto
{
    public class UserMainDataDTO
    {
        public string ClientId { get; set; }
        public string FullName { get; set; }        
        public string Phone { get; set; }
        public string Email { get; set; }

        public YakeenClientDTO Yakeen { get; set; }
        public List<Address> Addresses { get; set; }
        public List<DakhleeClient> Dakhli { get; set; }

        public List<FundingResponse> InitialFundings { get; set; }
        public List<FundingResponse> FinalFundings { get; set; }

        public List<InquiryRequest> Inquiries { get; set; }
        public List<SimahClient> simah { get; set; }
        public List<ApprovementQueue> Requests { get; set; }
    }
}
