namespace CREDIT.Application.DTO.Dto.Inquiry.Input
{
    public class UpdateInquiryDto
    {
        public decimal LoanAmount { set; get; } = 0;
        public string ExternalId { set; get; } = string.Empty;
        public string ClientId { set; get; } = string.Empty;
    }
}
