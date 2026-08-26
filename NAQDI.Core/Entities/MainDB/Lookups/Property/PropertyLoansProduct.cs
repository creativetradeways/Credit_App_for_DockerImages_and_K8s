using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Core.Entities.Base;

namespace CREDIT.Core.Entities.CREDIT.Lookups.Property
{
    [Table(nameof(PropertyLoansProduct), Schema = "LkpPrp")]
    public class PropertyLoansProduct : LookupEntity
    {
    }
}
