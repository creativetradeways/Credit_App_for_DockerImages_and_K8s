using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.CreditCard.Core.Dto.Integraion.Approval
{
    public class FinalApprovalFeesDTO
    {
        public decimal FeesValue { set; get; }
        public int FeesCode { set; get; }
        public decimal PercentageValue { get; set; }
    }
}
