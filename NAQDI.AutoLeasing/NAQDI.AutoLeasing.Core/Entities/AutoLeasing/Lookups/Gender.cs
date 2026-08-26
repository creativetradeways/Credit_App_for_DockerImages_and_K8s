using NAQDI.AutoLeasing.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups
{
    [Table(nameof(Gender))]
    public class Gender : LookupEntity
    {
        public string Code { set; get; }


    }
}
