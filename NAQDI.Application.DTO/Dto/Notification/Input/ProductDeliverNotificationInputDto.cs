using System;

namespace CREDIT.Application.DTO.Dto.Notification.Input
{
    public class ProductDeliverNotificationInputDto
    {
        public string ReferenceId { set; get; }
        public int StatusCode { set; get; }
        public string StatusDescription { set; get; }
        public DateTime TransferDate { set; get; }
        public DateTime DeliverProduct { set; get; }
         
        public DateTime DeliverDate { set; get; }
        public decimal DeliverAmount { set; get; }  
    }


}
