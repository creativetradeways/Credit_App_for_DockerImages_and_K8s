using CREDIT.Core.Entities. Lookups;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.CREDIT.Approval.Vehicle;
using CREDIT.Core.Global;
using CREDIT.Core.Enum;

namespace CREDIT.Core.Entities. Approval
{
    [Table(nameof(SignedLoanContractAttachment), Schema = "Aprv")]

    public class SignedLoanContractAttachment  : FullAuditEntity
    {
        public static SignedLoanContractAttachment Create(string ReferenceId, string SignContractDetails, int AttachmentCode, string? CreateUser, string AttachmentNameAr, string AttachmentNameEn)
        {
            if (ReferenceId == null || AttachmentCode < 1 || SignContractDetails == null || 
                AttachmentNameAr == null || AttachmentNameEn == null )             
            {
                throw new AppException(ExceptionEnum.FieldIsRequired);
            }

            SignedLoanContractAttachment obj = new SignedLoanContractAttachment {

                ReferenceId = ReferenceId,
                SignContractDetails = SignContractDetails,
                AttachmentCode = AttachmentCode,
                CreateUser = CreateUser,
                AttachmentNameAr = AttachmentNameAr,
                AttachmentNameEn = AttachmentNameEn,
                
                IsContractSignedByNafith = true,
                CreateDate = DateTime.Now,
            };

            return obj;
        }

        [ForeignKey(nameof(AttachmentFormat))]
        public int AttachmentCode { private set; get; }
        public AttachmentFormat AttachmentFormat { set; get; }

        public string ReferenceId { private set; get; }
        public string SignContractDetails { get; private set; }
        public bool? IsContractSignedByNafith { get; private set; }

        [StringLength(100)]
        public string AttachmentNameAr { private set; get; }

        [StringLength(100)]
        public string AttachmentNameEn { private set; get; }
        public string FileName{ get; set; }

        #region Prs
        [ForeignKey(nameof(UserLoan))]
        public long? UserLoanId { get; set; }
        public virtual UserLoan UserLoan { get; set; }
        #endregion

        #region Vcl
        [ForeignKey(nameof(UserVehcile))]
        public long? UserVehcileId { get; set; }
        public virtual UserVehcile UserVehcile { get; set; }

        #endregion
    }
}
