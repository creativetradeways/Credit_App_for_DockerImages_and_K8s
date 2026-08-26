namespace CREDIT.Application.DTO.Dto.Users.Output
{
	public class ProviderUsersOutputDto
	{
		public string Name { get; set; }
		public string Email { get; set; }
		public string PhoneNumber { get; set; }
		public string UserID { get; set; }
		public bool IsBlocked { get; set; }
        public string ProductId { get; set; }
    }
}
