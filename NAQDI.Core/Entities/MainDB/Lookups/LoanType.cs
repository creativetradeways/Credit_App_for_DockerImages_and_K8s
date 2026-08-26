using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Core.Entities.Base;

namespace CREDIT.Core.Entities. Lookups
{
    [Table(nameof(LoanType), Schema = "Lkp")]
    public class LoanType : LookupEntity
    {
    }
}
