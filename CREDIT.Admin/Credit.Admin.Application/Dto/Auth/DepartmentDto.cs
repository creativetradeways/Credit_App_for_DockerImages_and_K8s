using System.ComponentModel.DataAnnotations;

namespace NQDI.Admin.Application.Dto.Auth
{
	public class DepartmentDto : EntityDto
	{
		public long? ParentDeptId { get; set; }
		[Required]
		[MaxLength(250)]		
		public string NameAr { get; set; }

		[Required]
		[MaxLength(250)]		
		public string NameEn { get; set; }
	}
}
