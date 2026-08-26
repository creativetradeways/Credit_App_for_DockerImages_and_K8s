using NAQDI.Core.Entities.Aqar;
using NAQDI.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.Core.Entities.Watheq
{
    [Table("DeedInfo")]
    public class DeedInfo : Entity
    {
        public decimal DeedArea { set; get; }
        public string DeedAreaText { set; get; }
        public bool IsRealEstateConstrained { set; get; }
        public bool IsRealEstateHalted { set; get; }
        public bool IsRealEstateMortgaged { set; get; }
        public bool IsRealEstateTestamented { set; get; }

        public long WatheqDetailId { set; get; }
        [ForeignKey(nameof(WatheqDetailId))]
        public WatheqDetail WatheqDetail { set; get; }
    }
}
