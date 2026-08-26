using System;

namespace NAQDI.Core.Dto.Notification.Input
{
    public class ProductDeliverNotificationInput
    {
        public string ReferenceId { set; get; }
        public int StatusCode { set; get; }
        public string StatusDescription { set; get; }
        public DateTime DeliverDate { set; get; }
        public decimal DeliverAmount { set; get; }
    }

    
}
