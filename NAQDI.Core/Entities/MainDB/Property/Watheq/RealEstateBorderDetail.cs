using CREDIT.Core.Entities.Base; 
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities.Watheq
{
    [Table("RealEstateBorderDetails", Schema ="Prp")]
    public class RealEstateBorderDetail : Entity
    {
        public string NorthLimitDescription { set; get; }
        public float NorthLimitLength { set; get; }
        public string NorthLimitLengthChar { set; get; }
        public string SouthLimitDescription { set; get; }
        public float SouthLimitLength { set; get; }
        public string SouthLimitLengthChar { set; get; }
        public string EastLimitDescription { set; get; }
        public string EastLimitLength { set; get; }
        public string EastLimitLengthChar { set; get; }
        public string WestLimitDescription { set; get; }
        public float WestLimitLength { set; get; }
        public string WestLimitLengthChar { set; get; }

        public long RealEstateDetailId { set; get; }
        [ForeignKey(nameof(RealEstateDetailId))]
        public RealEstateDetail RealEstateDetail { set; get; }
    }
}
