
using CREDIT.Core.Entities.Lookups;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Integration.Core.Entities.Integeration.HyperPay
{
    [Table(nameof(HyperPayAmount), Schema = "Lkp")]
    public class HyperPayAmount //: FullAuditEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public decimal Amount { get; set; }
        [ForeignKey(nameof(ProductType))]
        public int ProductTypeId {  set; get; }
        public ProductType ProductType { set; get; }

        public DateTime CreateDate { set; get; }=DateTime.Now;
        public DateTime UpdateDate { set; get; }= DateTime.Now;
        public string CreateUser { set; get; } = "System";
        public string UpdateUser { set; get; }="System";



    }
}
