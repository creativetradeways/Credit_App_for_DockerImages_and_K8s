using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.CREDIT.Lookups.Property;


namespace CREDIT.Core.Entities.Property
{
    [Table("AdditionalInformation", Schema = "Prp")]
    public class AdditionalInformation : FullAuditEntity
    {
        public string PropertyType { get; set; }

        public bool Electricity { get; set; }

        [StringLength(50)]
        public string Facade { get; set; }
        public bool Water { get; set; }
        public int PropertyLength { get; set; }
        public int PropertyWidth { get; set; }
        public int TotalFloors { get; set; }
        public bool Furniture { get; set; }
        public int NumberofParkings { get; set; }
        public int Apartments { get; set; }

        [ForeignKey(nameof(PropertyAge))]
        public int PropertyAgeId { get; set; }
        public PropertyAge PropertyAge { get; set; }

        public string Age { get; set; }

        [ForeignKey(nameof(AqarDetail))]
        public long? AqarDetailId { get; set; }
        public AqarDetail AqarDetail { get; set; }



        [ForeignKey(nameof(InitialFundingRequest))]
        public long? InitialFundingRequestId { get; set; }
        public InitialFundingRequest InitialFundingRequest { get; set; }
    }
}
