using CREDIT.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities. Approval
{
    [Table(nameof(InvoiceFile), Schema = "Aprv")]
    public class InvoiceFile : FullAuditEntity
    {
        public string FileName { set; get; }
        public string FilePath { set; get; }
        public string ServerIp { set; get; }
        [ForeignKey(nameof(Invoice))]
        public long InoviceId { get; set; }
        public Invoice Invoice { get; set; }

    }


}
