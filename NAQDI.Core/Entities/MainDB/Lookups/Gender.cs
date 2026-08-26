using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Core.Entities.Base;

namespace CREDIT.Core.Entities. Lookups
{
    [Table(nameof(Gender), Schema = "Lkp")]
    public class Gender : LookupEntity
    {
        public string Code { set; get; }


    }
}
