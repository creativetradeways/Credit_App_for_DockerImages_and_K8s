using CREDIT.Auth.Core.Entities.Base;
using CREDIT.Auth.Core.Enum;
using CREDIT.Core.Entities.Lookups;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Auth.Core.Entities.Tickets
{
    public class UserTicketComment : AuditEntity
    {
        [Key]
        public int Id { get; set; }
        
        public string Comment { get;  set; }
      
        
        [ForeignKey(nameof(Ticket))]
        public int? TicketId { get;  set; }
        public virtual UserTicket Ticket{ get;  set; }

    }
}
