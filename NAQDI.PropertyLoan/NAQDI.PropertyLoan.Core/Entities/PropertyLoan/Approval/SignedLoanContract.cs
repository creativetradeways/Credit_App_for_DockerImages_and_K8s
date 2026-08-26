using NAQDI.Core.Entities.PropertyLoan.Lookups;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NAQDI.Core.Entities.Base;

namespace NAQDI.Core.Entities.PropertyLoan.Approval
{
    public class SignedLoanContractAttachment  : FullAuditEntity
    {
        [ForeignKey(nameof(AttachmentFormat))]
        public int AttachmentCode { set; get; }
        public AttachmentFormat AttachmentFormat { set; get; }

        public string ReferenceId { set; get; }
        public string SignContractDetails { get; set; }
        public bool? IsContractSignedByNafith { get; set; }

        [StringLength(100)]
        public string AttachmentNameAr { set; get; }

        [StringLength(100)]
        public string AttachmentNameEn { set; get; }
        public string FileName{ get; set; }

        [ForeignKey(nameof(UserLoan))]
        public long UserLoanId { get; set; }
        public virtual UserLoan UserLoan { get; set; }
    }
}
