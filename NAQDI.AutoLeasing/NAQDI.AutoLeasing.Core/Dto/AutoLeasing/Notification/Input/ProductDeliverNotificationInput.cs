using System;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Notification.Input
{
    public class ProductDeliverNotificationInput
    {
        public string ReferenceId { set; get; }
        public int StatusCode { set; get; }
        public string StatusDescription { set; get; }
        public DateTime TransferDate { set; get; }
        public DateTime DeliverProduct { set; get; }
    }


}
