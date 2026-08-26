using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Notification.Input
{
    public class CommissionTransferNotificationInput
    {
        public string ReferenceId { set; get; }
        public int StatusCode { set; get; }
        public string StatusDescription { set; get; }
        public DateTime TransferDate { set; get; }
        public decimal TransferCommission { set; get; }
    }
}
