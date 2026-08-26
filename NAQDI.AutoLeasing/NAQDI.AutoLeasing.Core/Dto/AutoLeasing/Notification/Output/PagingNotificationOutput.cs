using System.Collections.Generic;
using NAQDI.AutoLeasing.Core.Dto.IDto;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Notification.Output
{
    public class PagingNotificationOutput<TEntity> : IPagingOutput<TEntity> where TEntity : class
    {
        public int Total { get; set; }
        public int TotalUnRead { get; set; }
        public IList<TEntity> Result { get; set; }
    }
}

