namespace NQDI.Admin.Core.IDto
{
	public interface IUserPagingInputDto : IPagingInputDto
	{
		public long? DepartmentId { get; set; }
	}
}
