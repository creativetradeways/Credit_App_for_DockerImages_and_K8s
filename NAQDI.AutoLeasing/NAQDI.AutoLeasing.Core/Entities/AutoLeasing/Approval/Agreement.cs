using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NAQDI.AutoLeasing.Core.Entities.Base;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Providers;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Approval
{
    [Table(nameof(Agreement))]
    public class Agreement : FullAuditEntity
    {

        [StringLength(15)]
        public string ExternalId { get; set; }
        [StringLength(15)]
        public string ReferenceId { get; set; }

        [ForeignKey(nameof(Provider))]
        public long ProviderId { get; set; }
        [StringLength(50)]
        public string ProviderName { get; set; }
        public string FileName { set; get; }
        public string FilePath { set; get; }
        public string ServerIp { set; get; }
    }

}
