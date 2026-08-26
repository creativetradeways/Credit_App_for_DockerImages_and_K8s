using NAQDI.Core.Entities.Aqar;
using NAQDI.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.Core.Entities.Watheq
{
    [Table("DeedDetails")]
    public class DeedDetail : Entity
    {
        public string DeedNumber { set; get; }
        public string DeedSerial { set; get; }
        public string DeedDate { set; get; }
        public string DeedText { set; get; }

        public long WatheqDetailId { set; get; }
        [ForeignKey(nameof(WatheqDetailId))]
        public WatheqDetail WatheqDetail { set; get; }

    }
}
