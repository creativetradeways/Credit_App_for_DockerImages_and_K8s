using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Dto.Integraion.Sayarah
{
    public class ReserveTheCarRequestDto
    {
        public string ReferenceId { get; set; }
        public string QuotationNo { get; set; }
        public string VehicleId { get; set; }
        public DateTime ReserveStartDate { get; set; }
        public DateTime ReserveEndDate { get; set; }

    }
}
