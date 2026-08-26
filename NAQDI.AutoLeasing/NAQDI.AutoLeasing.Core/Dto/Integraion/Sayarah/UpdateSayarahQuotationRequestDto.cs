using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Dto.Integraion.Sayarah
{
    public class UpdateSayarahQuotationRequestDto
	{
        public string ReferenceId { get; set; }
        public int VehicleModelYear { get; set; }
        public string VehicleMakerCode { get; set; }
        public string VehicleModelCode { get; set; }
        public bool NewVehicle { get; set; }
		public string ClientId { set; get; }
		public string ExternalId { get; set; }
        public string UserId { get; set; }
        public string Channel { get; set; }

	}
}
