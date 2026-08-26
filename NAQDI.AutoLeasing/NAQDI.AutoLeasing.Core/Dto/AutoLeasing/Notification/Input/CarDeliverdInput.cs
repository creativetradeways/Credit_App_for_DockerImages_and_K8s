using System;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Notification.Input
{
    public class CarDeliverdInput
    {
        public string ReferenceId { set; get; }
        public int StatusCode { set; get; }
        public string StatusDescription { set; get; }
        public DateTime DeliveredDate { set; get; }
    }
}
