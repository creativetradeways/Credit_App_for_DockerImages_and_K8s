using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Entities.Users;
namespace CREDIT.Core.Entities.Approval
{
    [Table(nameof(ApprovementRequestUser), Schema = "Aprv")]
    public class ApprovementRequestUser : FullAuditEntity
    {
        [ForeignKey(nameof(Provider))]
        public long ProviderId { get; set; }

        public Provider Provider { set; get; }
       
        public string UserId { get;  set; }
        public string UserName { get;  set; }
        public ApprovementQueue  ApprovementQueue { get; set; }
        [ForeignKey(nameof(ApprovementQueue))]
        public long ApprovementQueueId { get; set; }

        }
}