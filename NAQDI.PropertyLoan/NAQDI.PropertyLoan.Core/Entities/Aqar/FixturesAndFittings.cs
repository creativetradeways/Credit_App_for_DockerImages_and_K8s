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
    public class FixturesAndFittings : FullAuditEntity
    {
        public bool GypsumBoardDecoration { get; set; }
        public bool ElectricalGarageDoor { get; set; }
        public bool PorcelainFlooring { get; set; }

        [ForeignKey(nameof(AqarDetail))]
        public long? AqarDetailId { get; set; }
        public AqarDetail AqarDetail { get; set; }


        [ForeignKey(nameof(InitialFundingRequest))]
        public long? InitialFundingRequestId { get; set; }
        public InitialFundingRequest InitialFundingRequest { get; set; }
    }
}
