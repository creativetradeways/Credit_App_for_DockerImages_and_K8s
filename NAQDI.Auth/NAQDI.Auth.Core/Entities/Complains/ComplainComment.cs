using CREDIT.Auth.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Auth.Core.Entities.Complains
{
    [Table(nameof(ComplainComment))]
    public class ComplainComment : AuditEntity
    {
        [Key]
        public int Id { get; set; }
        public string Comment { get;  set; }
        [ForeignKey(nameof(Complain))]
        public long? ComplainId { get;  set; }
        public virtual Complain Complain { get;  set; }

    }
}