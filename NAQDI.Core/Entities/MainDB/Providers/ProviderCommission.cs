using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Providers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Entities.Providers
{
    [Table(nameof(ProviderCommission), Schema = "Prv")]

    public class ProviderCommission : FullAuditEntity
    {

        public long ProviderId { get; set; }
        public Provider Provider { get; set; }
        public int ProductId { get; set; }
        public ProductType ProductType { get; set; }
        [Column(TypeName = "decimal(10,3)")]
        public decimal AmountFrom { get; set; }
        [Column(TypeName = "decimal(10,3)")]
        public decimal AmountTo { get; set; }
        public bool IsActive { get; set; }
        public int CommissionTypeId { get; set; }
        [Column(TypeName = "decimal(10,3)")]
        public decimal Commission { get; set; }
        public CommissionType CommissionType { get; set; }
    }
}
