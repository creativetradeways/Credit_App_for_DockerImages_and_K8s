using CREDIT.Core.Entities.Base; 
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities.Watheq
{
    [Table("CourtDetails", Schema ="Prp")]
    public class CourtDetail :  Entity
    {
        public string DeedSource { set; get; }
        public string DeedCity { set; get; }

        public long WatheqDetailId { set; get; }
        [ForeignKey(nameof(WatheqDetailId))]
        public WatheqDetail WatheqDetail { set; get; }
    }
}
