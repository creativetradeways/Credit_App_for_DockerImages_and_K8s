namespace NQDI.Admin.Application.Dto
{
	public class NaqdiUserDto
	{
		public string Id { get; set; }
		public string ClientId { get; set; }
		public string UserName { get; set; }
		public string Email { get; set; }
		public string PhoneNumber { get; set; }
		public int? YakeenClientId { get; set; }
		public int? SimahReportId { get; set; }
		public int? DakhleeClientId { get; set; }
		public int? YakeenAddressId { get; set; }
	}
}
