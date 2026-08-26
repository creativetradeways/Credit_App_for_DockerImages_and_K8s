using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Dto.Integraion.Sayarah
{
    public class AmountTransferRequestDto
    {
        public string ReferenceId { get; set; } 
        public string QuotationNo { get; set; }
        public int StatusCode { get; set; }
        public string StatusDescription { set; get; }
        public DateTime TransferDate { get; set; }
        public decimal TransferAmount { get; set; }
    }
}
