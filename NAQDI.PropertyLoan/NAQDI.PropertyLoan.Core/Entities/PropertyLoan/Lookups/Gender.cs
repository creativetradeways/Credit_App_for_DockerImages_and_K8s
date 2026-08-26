using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using NAQDI.Core.Entities.Base;

namespace NAQDI.Core.Entities.PropertyLoan.Lookups
{
    [Table(nameof(Gender))]
    public class Gender : LookupEntity
    {
        public string Code { set; get; }


    }
}
