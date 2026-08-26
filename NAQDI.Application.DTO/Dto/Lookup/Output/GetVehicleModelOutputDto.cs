namespace CREDIT.Application.DTO.Dto.Lookup.Output
{
    public class GetVehicleModelOutputDto: EntityDto
    { 
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsActive { get; set; }
        public int VehicleMakerId { get; set; }

    }

}
