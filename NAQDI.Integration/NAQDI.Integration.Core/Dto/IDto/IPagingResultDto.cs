using System.Collections.Generic;

namespace CREDIT.Integration.Core.Dto.IDto
{
    public interface IPagingResultDto<TEntity> where TEntity : class
    {
        int Total { get; set; }

        IList<TEntity>? Result { get; set; }

    }
}
