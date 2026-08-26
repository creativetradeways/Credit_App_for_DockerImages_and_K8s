using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Core.Entities.Base;

namespace CREDIT.Core.Entities. Lookups
{
    [Table(nameof(DwellingType), Schema = "Lkp")]
    public class DwellingType : LookupEntity
    {
         
    }
}
