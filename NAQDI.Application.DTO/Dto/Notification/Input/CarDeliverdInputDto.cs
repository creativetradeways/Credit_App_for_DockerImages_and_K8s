using System;

namespace CREDIT.Application.DTO.Dto.Notification.Input
{
    public class CarDeliverdInputDto
    {
        public string ReferenceId { set; get; }
        public int StatusCode { set; get; }
        public string StatusDescription { set; get; }
        public DateTime DeliveredDate { set; get; }
    }
}
