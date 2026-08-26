using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Core.Entities.Base;

namespace CREDIT.Core.Entities. Lookups
{
    [Table(nameof(SocialStatus), Schema = "Lkp")]
    public class SocialStatus : LookupEntity
    {
    }
}
