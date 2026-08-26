using System;
namespace NQDI.Admin.Application.Dto
{
	public class ErrorLogDto : EntityDto
	{
		public DateTime CreateDate { get; set; }
		public string EntityName { get; set; }
		public string MethodName { get; set; }
		public string ErrorCode { get; set; }
		public string ErrorDescription { get; set; }
		public string CreateUser { get; set; }
	}
}
