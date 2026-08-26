using NAQDI.Core.Entities.PropertyLoan.Lookups;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NAQDI.Core.Entities.Base;
using NAQDI.Core.Entities.PropertyLoan.Funding;

namespace NAQDI.Core.Entities.Aqar
{
    public class LocationAndNearby : FullAuditEntity
    {
        [StringLength(50)]
        public string PropertyCoordinates { get; set; }

        [StringLength(100)]
        public string PropertyAddress { get; set; }

        [ForeignKey(nameof(City))]
        public int CityId { get; set; }
        public City City { get; set; }

        [StringLength(30)]
        public string PropertyCity { get; set; }

        [StringLength(10)]
        public string PropertyCityCode { get; set; }

        [ForeignKey(nameof(AqarDetail))]
        public long? AqarDetailId { get; set; }
        public AqarDetail AqarDetail { get; set; }

        [ForeignKey(nameof(InitialFundingRequest))]
        public long? InitialFundingRequestId { get; set; }
        public InitialFundingRequest InitialFundingRequest { get; set; }
    }
}
