using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Core.Entities.Base;

namespace CREDIT.Core.Entities. Lookups
{
    [Table(nameof(BankCode), Schema = "Lkp")]
    public class BankCode : LookupEntity
    {

    }
}
