using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Application.DTO.Dto.Approval.Output
{
    public class RequestsOutputDTO
    {
        public int ProductTypeId { set; get; }
        public string ProductType { set; get; }
        
        public long ProviderId { set; get; }
        public string Provider { set; get; }

        public DateTime CreateDate { get; set; }
        public DateTime? ProccessedOn { get; set; }

    }
}
