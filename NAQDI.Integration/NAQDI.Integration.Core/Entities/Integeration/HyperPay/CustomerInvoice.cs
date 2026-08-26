using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Providers;
using CREDIT.Integration.Core.Entities.Base;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace CREDIT.Integration.Core.Entities.Integeration.HyperPay
{
    [Table(nameof(CustomerInvoice), Schema = "Aprv")]
    public class CustomerInvoice : FullAuditEntity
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
        public string ServiceDescription { set; get; }
        public string Currency { set; get; }
        public DateTime SupplyDate { set; get; }
        public string QRCode { get; set; }
        public string PaymentMethod { get; set; }

        [ForeignKey(nameof(ProductType))]
        public long ProductTypeId { get; set; }
        public decimal VatRatio { get; set; }
        public decimal VatValue { get; set; }
        public decimal TotalAmount { get; set; }
        public string ClientId { get; set; }
        public string CheckOutId { get; set; }
    }

}
