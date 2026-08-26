using NAQDI.Core.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.Core.Entities.PropertyLoan.Users
{
    /// <summary>
    /// user table mapped from identity db , will be inserted in Property db 
    /// if not exist in init inquiry stage
    /// </summary>
    [Table(nameof(User))]
    public class User : FullAuditEntity
    {
        [StringLength(10)]
        public string ClientId { set; get; }
        [Key]
        [StringLength(128)]
        public string Id { set; get; }
        [StringLength(256)]
        public string UserName { set; get; }
        [StringLength(256)]
        public string Email { set; get; }
        [StringLength(50)]
        public string PhoneNumber { set; get; }
        public int? YakeenClientId { set; get; }
        public int? SimahReportId { set; get; }
        public int? DakhleeClientId { set; get; }
        public int? YakeenAddressId { set; get; }
        public bool IsActive { get; set; }



    }
}
