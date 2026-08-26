using System.Collections.Generic;
using CREDIT.Core.Dto.IDto;

namespace CREDIT.Core.Dto
{
    public class PagingOutput<TEntity> : IPagingOutput<TEntity> where TEntity : class
    {
        public int Total { get; set; }
        public IList<TEntity> Result { get; set; }

    }
}

