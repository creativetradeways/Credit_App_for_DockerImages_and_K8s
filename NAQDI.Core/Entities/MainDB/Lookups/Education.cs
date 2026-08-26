using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Core.Entities.Base;

namespace CREDIT.Core.Entities. Lookups
{
    [Table(nameof(Education), Schema = "Lkp")]
    public class Education : LookupEntity
    {
       

    }
}
