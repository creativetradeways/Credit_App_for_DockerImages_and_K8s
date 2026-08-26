using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Integration.Core.Entities.Base;

namespace CREDIT.Integration.Core.Entities.Integeration.Elm
{
    [Table(nameof(MobileVerificationClient), Schema = "Intg")]
    public class MobileVerificationClient : FullAuditEntity
    {

        [StringLength(10)]
        public string ClientId { set; get; }
        public string PhoneNumber { set; get; }

        public bool Status { set; get; }

    }
}
