using NAQDI.Core.Entities.Aqar;
using NAQDI.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.Core.Entities.Watheq
{
    [Table("CourtDetails")]
    public class CourtDetail : Entity
    {
        public string DeedSource { set; get; }
        public string DeedCity { set; get; }

        public long WatheqDetailId { set; get; }
        [ForeignKey(nameof(WatheqDetailId))]
        public WatheqDetail WatheqDetail { set; get; }
    }
}
