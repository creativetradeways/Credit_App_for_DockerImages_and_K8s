using NAQDI.Core.Entities.Base;
using NAQDI.Core.Entities.PropertyLoan.Lookups;
using NAQDI.Core.Entities.PropertyLoan.Providers;
using NAQDI.Core.Entities.PropertyLoan.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.Core.Entities.PropertyLoan.Approval
{
    [Table(nameof(Invoice))]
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
    }


}
