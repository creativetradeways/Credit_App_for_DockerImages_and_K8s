using System.Collections.Generic;
namespace NQDI.Admin.Application.Dto.Auth
{
	public class PermissionTreeDto
	{
		public long key { get; set; }
		public string Label { get; set; }
		public List<PermissionTreeDto> Children { get; set; }
	}
}
