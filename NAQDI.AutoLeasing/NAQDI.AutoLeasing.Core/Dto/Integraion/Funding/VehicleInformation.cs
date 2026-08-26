using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Dto.Integraion.Funding
{
    public class VehicleInformationDTO
    {
        public int VehicleIdTypeCode { set; get; }
        public int VehicleId { set; get; }

        public int VehicleModelYear { get; set; }
        public string VehicleMaker { get; set; }
        public string VehicleMakerCode { get; set; }
        public string VehicleModel { get; set; }
        public string VehicleModelCode { get; set; }
        public string VehicleMajorColor { get; set; }
        public string VehicleMajorColorCode { get; set; }
        public string VehicleBodyTypeCode { get; set; }
        public string VehicleRegPlaceCode { get; set; }
        public string VehicleRegPlace { get; set; }
        public string VehicleRegExpiryDate { get; set; }
        public int VehicleCylinders { get; set; }
        public int   VehicleWeight { get; set; }
        public int VehicleLoad { get; set; }
        public bool VehicleOwnerTransfer { get; set; }
        public string VehicleChassisNumber { get; set; }
        public string VehicleOwnerName { get; set; }
        public long VehicleValue { get; set; }
        public int DeductibleValue { get; set; }
        public int VehicleEngineSizeCode { get; set; }
        public int VehicleUseCode { get; set; }
        public int VehicleMileage { get; set; }

        public int VehicleTransmissionTypeCode { set; get; }
        public int VehicleMileageExpectedAnnualCode { set; get; }
        public int VehicleAxleWeight { get; set; }
        public bool VehicleModification { get; set; }
        public string VehicleModificationDetails { get; set; }  
        public List<VehicleSpecificationDto> VehicleSpecifications { get; set; }
    }
}
