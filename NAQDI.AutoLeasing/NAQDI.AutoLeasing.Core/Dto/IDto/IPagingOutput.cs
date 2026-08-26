using System.Collections.Generic;

namespace NAQDI.AutoLeasing.Core.Dto.IDto
{
    public interface IPagingOutput<TEntity> where TEntity : class
    {
        int Total { get; set; }
        IList<TEntity>? Result { get; set; }

    }
}
