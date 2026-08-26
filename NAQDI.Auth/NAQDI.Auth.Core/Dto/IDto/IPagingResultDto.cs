using System.Collections.Generic;

namespace CREDIT.Auth.Core.Dto.IDto
{
    public interface IPagingResultDto<TEntity> where TEntity : class
    {
        int Total { get; set; }

        IList<TEntity>? Result { get; set; }

    }
}
