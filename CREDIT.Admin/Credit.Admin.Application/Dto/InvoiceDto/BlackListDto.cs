using System;
namespace NQDI.Admin.Application.Dto
{
	public class BlackListDto : EntityDto
	{
		public int Id { get; set; }
		public string CreateUser { get; set; }
		public string CreateUserName { get; set; }
		public string UpdateUser { get; set; }
		public string UpdateUserName { get; set; }
		public DateTime CreateDate { get; set; }
		public DateTime? UpdateDate { get; set; }
		public string ReferenceID { get; set; }
		public int ClientIDTypeCode { get; set; }
		public string ClientID { get; set; }
		public string ClientFullNameEn { get; set; }
		public string ClientFullNameAr { get; set; }
		public bool IsTheUserOnBlacklist { get; set; }
	}
}
