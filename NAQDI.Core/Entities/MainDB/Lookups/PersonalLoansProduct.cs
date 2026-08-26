using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Core.Entities.Base;

namespace CREDIT.Core.Entities. Lookups
{
    [Table(nameof(PersonalLoansProduct), Schema = "Lkp")]
    public class PersonalLoansProduct : LookupEntity
    {
    }
}
