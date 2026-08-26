using System;

namespace CREDIT.Application.DTO.Dto.Notification.Input
{
    public class ExtractingPlateInputDto
    {
        public string ReferenceId { set; get; }
        public int StatusCode { set; get; }
        public string StatusDescription { set; get; }
        public int VehicleIdTypeCode { set; get; }
        public string VehicleId { set; get; }
        public DateTime Date { set; get;}
        public DateTime EstimatedVehicleDeliveryTime { set; get; }
    }
}
