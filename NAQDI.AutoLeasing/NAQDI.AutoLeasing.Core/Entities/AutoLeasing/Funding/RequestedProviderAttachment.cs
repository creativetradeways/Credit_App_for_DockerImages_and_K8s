using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NAQDI.AutoLeasing.Core.Enum;
using NAQDI.AutoLeasing.Core.Entities.Base;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Funding
{
    public class RequestedProviderAttachment: AuditEntity
    {
        public AttachmentEnum AttachmentCode { set; get; }

        [StringLength(50)]
        public string AttachmentNameAr { set; get; }
        [StringLength(50)]
        public string AttachmentNameEn { set; get; }
        public long FundingResponseId { set; get; }
        public FundingResponse FundingResponse { set; get; }
        public int ProviderId { set; get; }
        public string ReferenceId { set; get; }
        public string ExternalId { set; get; }


        public bool? IsUploaed { set; get; }
        public string ActualFileName { get; set; }
        public string ActualPath { get; set; }

    }
}
