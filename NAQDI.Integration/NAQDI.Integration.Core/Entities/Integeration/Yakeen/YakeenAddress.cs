using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Integration.Core.Entities.Base;

namespace CREDIT.Integration.Core.Entities.Integeration.Yakeen
{
    [Table(nameof(YakeenAddress), Schema = "Intg")]
    public class YakeenAddress : FullAuditEntity
    {
        [StringLength(10)]
        public string ClientId { set; get; }
        public int BuildingNumber { get; set; }
        public int ZipCode { get; set; }
        [StringLength(50)]
        public string AdditionalNumber { get; set; }
        public int UnitNumber { get; set; }
        [StringLength(3)]
        public string CityCode { get; set; }
        [StringLength(50)]
        public string City { get; set; }
        [StringLength(50)]
        public string District { get; set; }
        [StringLength(50)]
        public string Street { get; set; }
        public bool IsExpired { set; get; }
        [StringLength(50)]
        public string PostCode { get; set; }
        [StringLength(50)]
        public string Latitude { get; set; }
        [StringLength(50)]
        public string Longitude { get; set; }

        [StringLength(50)]
        public string City_L2 { get; set; }
        [StringLength(50)]
        public string Street_L2 { get; set; }
        [StringLength(50)]
        public string District_L2 { get; set;}

    }
}
