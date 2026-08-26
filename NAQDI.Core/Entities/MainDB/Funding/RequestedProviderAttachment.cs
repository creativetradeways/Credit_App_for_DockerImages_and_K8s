using CREDIT.Core.Entities. Lookups;
using CREDIT.Core.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Core.Entities.Base;

namespace CREDIT.Core.Entities. Funding
{
    [Table(nameof(RequestedProviderAttachment), Schema = "Fnd")]
    public class RequestedProviderAttachment: AuditEntity
    {
        public static RequestedProviderAttachment Create(int ProviderId, AttachmentEnum AttachmentCode, string CreateUser, string AttachmentNameAr,
            string AttachmentNameEn, string ExternalId, string ReferenceId)
        {
            RequestedProviderAttachment obj = new RequestedProviderAttachment();
            obj.ProviderId = ProviderId;
            obj.AttachmentCode = AttachmentCode;
            obj.CreateUser = CreateUser;
            obj.CreateDate = DateTime.Now;
            obj.AttachmentNameAr = AttachmentNameAr;
            obj.AttachmentNameEn = AttachmentNameEn;
            obj.ExternalId = ExternalId;
            obj.ReferenceId = ReferenceId;

            return obj;
        }
        
        [Column(TypeName = "int")]
        public AttachmentEnum AttachmentCode { private set; get; }

        [StringLength(50)]
        public string AttachmentNameAr { private set; get; }
        [StringLength(50)]
        public string AttachmentNameEn { private set; get; }
        public long FundingResponseId { set; get; }
        public FundingResponse FundingResponse { set; get; }
        public int ProviderId { private set; get; }
        public string ReferenceId { private set; get; }
        public string ExternalId { private set; get; }


        public bool? IsUploaed { set; get; }
        public string ActualFileName { get; set; }
        public string ActualPath { get; set; }

    }
}
