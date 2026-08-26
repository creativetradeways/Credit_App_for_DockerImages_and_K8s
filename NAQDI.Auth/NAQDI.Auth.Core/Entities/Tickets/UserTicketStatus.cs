using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Entities.Base;

namespace CREDIT.Auth.Core.Entities.Tickets
{
    public class UserTicketStatus : LookupEntity
    {
        public ICollection<UserTicket> UserTickets { get; set; }
    }
}
