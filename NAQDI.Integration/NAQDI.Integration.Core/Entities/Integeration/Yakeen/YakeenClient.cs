using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Integration.Core.Entities.Base;

namespace CREDIT.Integration.Core.Entities.Integeration.Yakeen
{
    [Table(nameof(YakeenClient), Schema = "Intg")]
    public class YakeenClient : FullAuditEntity
    {
        [StringLength(20)]
        public string ClientId { get; set; }
        [StringLength(10)]
        public string DateOfBirth { set; get; }
        [StringLength(50)]
        public string FirstNameAr { set; get; }
        [StringLength(50)]
        public string MiddelNameAr { set; get; }
        [StringLength(50)]
        public string FatherNameT { set; get; }

        [StringLength(50)]
        public string FamilyNameT { set; get; }
        [StringLength(50)]
        public string LastNameAr { set; get; }
        [StringLength(50)]
        public string FirstNameT { set; get; }
        [StringLength(50)]
        public string GrandFatherNameT { get; set; }
        [StringLength(4)]
        public string NationalityCode { set; get; }
        [StringLength(1)]
        public string GenderCode { set; get; }
        [StringLength(50)]
        public string SexDescAr { get; set; }
        [StringLength(50)]
        public string SexDescEn { get; set; }
        [StringLength(50)]
        public string MaritalStatusDescAr { set; get; }
        [StringLength(50)]
        public string MaritalStatusDescEn { get; set; }
        public string IdIssuePlaceDescEN { set; get; }
        public string IdIssuePlaceDescAR { set; get; }
        public bool Expired { set; get; }
        public string IdIssueDate { set; get; }
        public string IdExpirationDate { get; set; }
        public int ClientIDTypeCode { set; get; }

        public string MaritalStatusCode { get; set; }
        public string SexCode { get; set; }

    }
}
