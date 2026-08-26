using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Core.Entities.Approval
{
    [Table(nameof(Invoice), Schema = "Aprv")]
    public class Invoice : FullAuditEntity
    {
        [StringLength(15)]
        public string SerialNo { set; get; }
        [StringLength(15)]
        public string ExternalId { get; set; }
        [StringLength(15)]
        public string ReferenceId { get; set; }

        [ForeignKey(nameof(Provider))]
        public long ProviderId { get; set; }
        [StringLength(50)]
        public string ProviderName { get; set; }
        public string QRCodeImagePath { set; get; }
        public List<InvoiceFile> InvoiceFile { get; set; }
        public string QRCode { get; set; }

        [ForeignKey(nameof(ProductType))]
        public long ProductTypeId { get; set; }
        public bool IsPercenctage { get; set; }
        public decimal CommissionPercentage { get; set; }
        public decimal CommissionFixedAmount { get; set; }
        public decimal CommissionValueWithOutVAT { get; set; }
        public decimal VatRatio { get; set; }
        public decimal VatValue { get; set; }
        public decimal TotalCommissionValue { get; set; }
        public decimal TotalAmountFinancing { set; get; }
        public int InvoiceStatus { set; get; }= 0;
    }

}