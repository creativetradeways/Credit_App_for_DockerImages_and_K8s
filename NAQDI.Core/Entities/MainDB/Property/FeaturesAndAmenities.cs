using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.Funding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Entities.Property
{
    [Table("FeaturesAndAmenities", Schema = "Prp")]
    public class FeaturesAndAmenities : FullAuditEntity
    {
        public bool Yard { get; set; }
        public bool MaidsRoom { get; set; }
        public bool DriverRoom { get; set; }
        public bool WalkInCloset { get; set; }
        public bool Annex { get; set; }
        public bool RoofTop { get; set; }
        public bool IndoorParking { get; set; }
        public bool AdditionalStairCasee { get; set; }
        public bool TwoSeparateEntrances { get; set; }


        [ForeignKey(nameof(AqarDetail))]
        public long? AqarDetailId { get; set; }
        public AqarDetail AqarDetail { get; set; }


        [ForeignKey(nameof(InitialFundingRequest))]
        public long? InitialFundingRequestId { get; set; }
        public InitialFundingRequest InitialFundingRequest { get; set; }
    }
}
