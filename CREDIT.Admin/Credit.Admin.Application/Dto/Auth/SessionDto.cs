namespace NQDI.Admin.Application.Dto.Auth
{
	public class SessionDto
	{
		public string UserId { get; set; }
		public string UserName { get; set; }
		public long UserDepartment { get; set; }
		public bool? IsAdmin { get; set; }
		public string[] Permissions { get; set; }
	}
}
