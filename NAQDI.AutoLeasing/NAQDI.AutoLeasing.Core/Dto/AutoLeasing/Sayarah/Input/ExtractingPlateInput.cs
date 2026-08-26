using System;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Sayarah.Input
{
    public class ExtractingPlateInput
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