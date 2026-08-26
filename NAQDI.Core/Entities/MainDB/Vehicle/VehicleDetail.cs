using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.CREDIT.Lookups.Vehicle;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities.CREDIT.Vehicle
{
    [Table("VehicleDetail", Schema = "Vcl")]
    public class VehicleDetail : AuditEntity
    {
        [Key]
        public long Id { set; get; }
        public int VehicleId { set; get; }
        public int VehicleModelYear { set; get; }



        public int? VehicleIdTypeCode { set; get; }
        public int? VehicleIdTypeId { set; get; }     
        [ForeignKey("VehicleIdTypeId")]
        public VehicleIdType VehicleIdType { set; get; }
       


        public int? VehicleMakerCode { set; get; }
        public int? VehicleMakerId { set; get; }

        [ForeignKey("VehicleMakerId")]
        public VehicleMaker VehicleMaker { set; get; }



        public int? VehicleModelCode { set; get; }
        public int? VehicleModelId { set; get; }

        [ForeignKey("VehicleModelId")]
        public VehicleModel VehicleModel { set; get; }


        public int? VehicleSupplierCode { set; get; }
        public int? VehicleSupplierId { set; get; }

        [ForeignKey("VehicleSupplierId")]
        public VehicleSupplier VehicleSupplier { set; get; }


        public int? VehicleMarketPlaceCode { set; get; }
        public int? VehicleMarketPlaceId { set; get; }

        [ForeignKey("VehicleMarketPlaceId")]
        public VehicleSupplier VehicleMarketPlace { set; get; }


        public int? VehicleMajorColorCode { set; get; }
        public int? VehicleMajorColorId { set; get; }

        [ForeignKey("VehicleMajorColorId")]
        public VehicleColor VehicleColor { set; get; }



        public int? VehicleBodyTypeCode { set; get; }
        public int? VehicleBodyTypeId { set; get; }

        [ForeignKey("VehicleBodyTypeId")]
        public VehicleBodyType VehicleBodyType { set; get; }



        public int VehicleRegPlaceCode { set; get; }
        [ForeignKey("VehicleRegPlaceCode")]
        public City City { set; get; }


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
        [ForeignKey("VehicleEngineSizeCode")]
        public VehicleEngineSize VehicleEngineSize { set; get; }


        public int VehicleUseCode { set; get; }
        [ForeignKey("VehicleUseCode")]

        public VehicleUse VehicleUse { set; get; }
        public int VehicleMileage { set; get; }
        public int VehicleTransmissionTypeCode { set; get; }
        [ForeignKey("VehicleTransmissionTypeCode")]

        public TransmissionType TransmissionType { set; get; }


        public int VehicleMileageExpectedAnnualCode { set; get; }
        [ForeignKey("VehicleMileageExpectedAnnualCode")]

        public Mileage Mileage { set; get; }

        public int VehicleAxleWeight { set; get; }
        public bool VehicleModification { set; get; }

        public string VehicleModificationDetails { set; get; }


        [ForeignKey("SayarahResponse")]
        public long SayarahResponseId { set; get; }
        public SayarahResponse SayarahResponse { set; get; }

        public List<VehicleSpecification> VehicleSpecifications { set; get; }


        public string VehicleMajorColor { set; get; }

        public string VehicleRegPlace { set; get; }
        public string VehiclePicture { set; get; }
        public string VehicleMakerLogo { set; get; }

        public string VehicleFuel { get; set; }
    }
}
