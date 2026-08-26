namespace CREDIT.Application.DTO.Dto.Inquiry.Output
{
    public class InitInquiryOutputDto
    {
        public decimal? Allowances { get; set; }
        public decimal? BaiscMonthlySalary { get; set; }
        public int? JobSectorCode { get; set; }
        public decimal? Totalcurrentloansdeduction { get; set; }
        public bool IsPaymentUsedForRequest { get; set; }= true;
    }
}
