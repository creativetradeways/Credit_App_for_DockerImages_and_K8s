using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Application.DTO.Dto.Notification.Input
{
    public class CommissionTransferNotificationInputDto
    {
        public string ReferenceId { set; get; }
        public int StatusCode { set; get; }
        public string StatusDescription { set; get; }
        public DateTime TransferDate { set; get; }
        public decimal TransferCommission { set; get; }
    }
}
