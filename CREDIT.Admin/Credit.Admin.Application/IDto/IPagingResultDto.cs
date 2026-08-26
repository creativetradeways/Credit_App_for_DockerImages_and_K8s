using System.Collections.Generic;
namespace NQDI.Admin.Core.IDto
{
	public interface IPagingResultDto<TEntity> where TEntity : class
	{
		int Total { get; set; }
		IList<TEntity> Result { get; set; }
	}
}
