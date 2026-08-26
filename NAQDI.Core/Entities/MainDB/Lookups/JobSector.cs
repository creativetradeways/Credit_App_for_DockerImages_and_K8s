using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Core.Entities.Base;

namespace CREDIT.Core.Entities. Lookups
{
    [Table(nameof(JobSector), Schema = "Lkp")]
    public class JobSector : LookupEntity
    {
        public bool IsGovernment { get; set; }
        public bool IsSaudi { get; set; }
        public bool IsMuqeem { get; set; }
    }
}
