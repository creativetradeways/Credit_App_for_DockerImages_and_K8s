using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities. Providers;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities. Approval
{
    [Table(nameof(Agreement), Schema = "Aprv")]
    public class Agreement : FullAuditEntity
    {
         
        public static Agreement Create(string CreateUser, string CreateUserName, string ExternalId, long ProviderId, string ProviderName, string ReferenceId,
            string ServerIp)
        {
            Agreement obj = new Agreement();

            obj.CreateDate = DateTime.Now;
            obj.CreateUser = CreateUser;
            obj.CreateUserName = CreateUserName;
            obj.ExternalId = ExternalId;
            obj.ProviderId = ProviderId;
            obj.ProviderName = ProviderName;
            obj.ReferenceId = ReferenceId;
            obj.ServerIp = ServerIp;

            return obj;
        }

        public void SetFileData(string fileName, string path)
        {
            this.FileName = fileName;
            this.FilePath = path;
        }

        [StringLength(15)]
        public string ExternalId { get; private set; }
        [StringLength(15)]
        public string ReferenceId { get; private set; }

        [ForeignKey(nameof(Provider))]
        public long ProviderId { get; private set; }
        [StringLength(50)]
        public string ProviderName { get; private set; }
        public string FileName { private set; get; }
        public string FilePath { private set; get; }
        public string ServerIp { private set; get; } 
    }

}
