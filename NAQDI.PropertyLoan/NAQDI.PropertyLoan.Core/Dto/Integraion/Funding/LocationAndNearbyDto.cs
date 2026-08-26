using NAQDI.Core.Entities.PropertyLoan.Lookups;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.Core.Dto.Integraion.Funding
{
    public class LocationAndNearbyDto
    {
        public string PropertyCoordinates { get; set; }
        public string PropertyAddress { get; set; }
        public string PropertyCity { get; set; }
        public string PropertyCityCode { get; set; }
    }
}
