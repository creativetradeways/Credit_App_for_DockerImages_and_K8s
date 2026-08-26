using NAQDI.AutoLeasing.Core.Dto.Integraion.Funding;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Sayarah;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.AutoLeasing.Core.Dto.Integraion.Sayarah
{
    public class VehicleDetailDto
    {
        public int VehicleId { set; get; }
        public int VehicleIdTypeCode { set; get; }         
        public int VehicleModelYear { set; get; }
        public string VehicleMaker { set; get; }
        public int VehicleMakerCode { set; get; } 
        public string VehicleModel { set; get; }
        public int VehicleModelCode { set; get; }
        public string VehicleMajorColor { set; get; }
        public int VehicleMajorColorCode { set; get; }
        public string VehicleBodyTypeCode { set; get; }
        public int  VehicleRegPlaceCode { set; get; }
        public string VehicleRegPlace { set; get; }
        public string VehicleRegExpiryDate { set; get; }
        public int VehicleCylinders { set; get; }
        public int VehicleWeight { set; get; }
        public int VehicleLoad { set; get; }
        public bool VehicleOwnerTransfer { set; get; }
        public string VehicleChassisNumber { set; get; }
        public string VehicleOwnerName { set; get; }
        public long VehicleValue { set; get; }
        public long DeductibleValue { set; get; }
        public int VehicleEngineSizeCode { set; get; }        
        public int VehicleUseCode { set; get; }        
        public int VehicleMileage { set; get; }
        public int VehicleTransmissionTypeCode { set; get; }
        public int VehicleMileageExpectedAnnualCode { set; get; }
        public int VehicleAxleWeight { set; get; }
        public bool VehicleModification { set; get; }
        public string VehicleModificationDetails { set; get; }
        public string VehiclePicture { set; get; }
        public string VehicleMakerLogo { set; get; }
        public List<VehicleSpecificationDto> VehicleSpecifications { set; get; }
        public List<AttachmentDto> Attachment { set; get; }
        public string VehicleFuel { get; set; }

    }
}
