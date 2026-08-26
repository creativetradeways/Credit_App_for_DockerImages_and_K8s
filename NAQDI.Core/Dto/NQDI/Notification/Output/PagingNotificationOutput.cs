using System.Collections.Generic;
using CREDIT.Core.Dto.IDto;

namespace CREDIT.Core.Dto. Notification.Output
{
    public class PagingNotificationOutput<TEntity> : IPagingOutput<TEntity> where TEntity : class
    {
        public int Total { get; set; }
        public int TotalUnRead { get; set; }
        public IList<TEntity> Result { get; set; }
    }
}

