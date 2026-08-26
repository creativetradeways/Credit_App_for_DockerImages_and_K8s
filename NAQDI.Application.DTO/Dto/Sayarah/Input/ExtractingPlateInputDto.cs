using System;

namespace CREDIT.Application.DTO.Dto.Sayarah.Input
{
    public class ExtractingPlateInputDto
    {
        public string ReferenceId { set; get; }
        public int StatusCode { set; get; }
        public string StatusDescription { set; get; }
        public DateTime Date { set; get; }
        public DateTime Estimatedvehicledeliverytime { set; get; }
        public int VehicleId { set; get; }
        public int VehicleIdTypeCode { set; get; }


    }
}