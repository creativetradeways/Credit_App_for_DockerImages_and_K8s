namespace NQDI.Admin.Application.Dto.Auth
{
	public class PermissionDto : EntityDto
	{
		public string Name { get; set; }
		public string CategoryName { get; set; }
		public string Desc { get; set; }
		public bool Show { get; set; }
	}
}
