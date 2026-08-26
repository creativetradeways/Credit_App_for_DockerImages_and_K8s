using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Core.Entities.Base;

namespace CREDIT.Core.Entities. Lookups
{
    [Table(nameof(ResidentialType), Schema = "Lkp")]
    public class ResidentialType : LookupEntity
    {
    }
}
