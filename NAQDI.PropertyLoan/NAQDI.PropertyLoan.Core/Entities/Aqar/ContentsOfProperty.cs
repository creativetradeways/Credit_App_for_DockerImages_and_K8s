using NAQDI.Core.Entities.Base;
using NAQDI.Core.Entities.PropertyLoan.Funding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.Core.Entities.Aqar
{
    public class ContentsOfProperty : FullAuditEntity
    {
        public int BedRooms { get; set; }
        public int BathRooms { get; set; }
        public int LivingRooms { get; set; }
        public int LandArea { get; set; }
        public int BuiltUpArea { get; set; }

        [ForeignKey(nameof(AqarDetail))]
        public long? AqarDetailId { get; set; }
        public AqarDetail AqarDetail { get; set; }

        [ForeignKey(nameof(InitialFundingRequest))]
        public long? InitialFundingRequestId { get; set; }
        public InitialFundingRequest InitialFundingRequest { get; set; }
    }
}
