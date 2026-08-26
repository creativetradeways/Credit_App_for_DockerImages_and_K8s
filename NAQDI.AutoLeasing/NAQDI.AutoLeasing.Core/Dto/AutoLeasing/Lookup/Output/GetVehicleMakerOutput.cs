using System.Collections.Generic;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Lookup.Output
{
    public class GetVehicleMakerOutput : Entity
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsActive { get; set; }
        public  List<GetVehicleModelOutput> VehicleModels { get; set; }
    }

}
