using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.Providers;

namespace CREDIT.Core.Entities.Property
{

    [Table("AqarResponse", Schema ="Prp")]
    public class AqarResponse : AuditEntity
    {
        public string ReferenceId { set; get; }
        public int StatusCode { get; set; }
        public string Errors { get; set; }
        public string QuotationNo { get; set; }
        public DateTime QuotationExpiryDate { get; set; }
        public DateTime QuotationDate { get; set; }
        public List<AqarDetail> AqarDetails { get; set; }

        [ForeignKey("AqarRequest")]
        public long AqarRequestId { set; get; }
        public AqarRequest AqarRequest { set; get; }


        [ForeignKey(nameof(Provider))]
        public long ProviderId { get; set; }
        public Provider Provider { set; get; }

    }
}
