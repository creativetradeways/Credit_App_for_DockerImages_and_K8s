using System.Collections.Generic;
using NAQDI.Core.Dto.IDto;

namespace NAQDI.Core.Dto.PropertyLoan
{
    public class PagingOutput<TEntity> : IPagingOutput<TEntity> where TEntity : class
    {
        public int Total { get; set; }
        public IList<TEntity> Result { get; set; }

    }
}

