using System.Collections.Generic;
using NAQDI.AutoLeasing.Core.Dto.IDto;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing
{
    public class PagingOutput<TEntity> : IPagingOutput<TEntity> where TEntity : class
    {
        public int Total { get; set; }
        public IList<TEntity> Result { get; set; }

    }
}

