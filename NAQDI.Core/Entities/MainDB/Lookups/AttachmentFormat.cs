using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Core.Entities.Base;

namespace CREDIT.Core.Entities. Lookups
{
    [Table(nameof(AttachmentFormat), Schema = "Lkp")]
    public class AttachmentFormat : LookupEntity
    {
    }
}
