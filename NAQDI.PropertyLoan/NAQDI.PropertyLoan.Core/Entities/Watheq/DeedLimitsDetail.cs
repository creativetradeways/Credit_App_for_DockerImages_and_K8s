using NAQDI.Core.Entities.Aqar;
using NAQDI.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.Core.Entities.Watheq
{
    [Table("DeedLimitsDetails")]
    public class DeedLimitsDetail : Entity
    {
        public string NorthLimitName { set; get; }
        public string NorthLimitDescription { set; get; }
        public float NorthLimitLength { set; get; }
        public string NorthLimitLengthChar { set; get; }
        public string SouthLimitName { set; get; }
        public string SouthLimitDescription { set; get; }
        public float SouthLimitLength { set; get; }
        public string SouthLimitLengthChar { set; get; }
        public string EastLimitName { set; get; }
        public string EastLimitDescription { set; get; }
        public float EastLimitLength { set; get; }
        public string EastLimitLengthChar { set; get; }
        public string WestLimitName { set; get; }
        public string WestLimitDescription { set; get; }
        public float WestLimitLength { set; get; }
        public string WestLimitLengthChar { set; get; }

        public long WatheqDetailId { set; get; }
        [ForeignKey(nameof(WatheqDetailId))]
        public WatheqDetail WatheqDetail { set; get; }
    }
}
