using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities.Base
{
    public class TransationEntity : BaseTransationEntity, IBaseTransactionEntity
    {
        [MaxLength(450)]
        [Column(Order = 1)]
        public string CreateUser { get; set; }

        [MaxLength(450)]
        [Column(Order = 2)]
        public string UpdateUser { get; set; }

        [Column(Order = 3)]
        public DateTime CreateDate { get; set; }

        [Column(Order = 4)]
        public DateTime? UpdateDate { get; set; }

        [Column(Order = 5)]
        public bool IsDeleted { get; set; }
        
        [MaxLength(450)]
        [Column(Order = 6)]
        public string DeleteUserId { get; set; }
    }

    public class FullAuditEntity:AuditEntity, IFullAuditEntity
    {
        [Column(Order = 7)]
        public bool IsDeleted { get; set; }
        [MaxLength(450)]
        [Column(Order = 8)]
        public string DeleteUserId { get; set; }
    }

    public class FullAuditEntity<TKey> : AuditEntity<TKey>, IFullAuditEntity<TKey> where TKey : Type
    {
        [Column(Order = 7)]
        public bool IsDeleted { get; set; }
        [MaxLength(450)]
        [Column(Order = 8)]
        public string DeleteUserId { get; set; }

    }
}
