using System.Collections.Generic;

namespace CREDIT.Application.DTO.Dto.Lookup.Output
{
    public class GetVehicleMakerOutputDto: EntityDto
    { 
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsActive { get; set; }
        public int VehicleSupplierId { get; set; }
        //public  List<GetVehicleModelOutputDto> VehicleModels { get; set; }
    }

}
