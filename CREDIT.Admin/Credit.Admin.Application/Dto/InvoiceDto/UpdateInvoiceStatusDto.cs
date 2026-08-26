using CREDIT.Auth.Core.Enum;

namespace Credit.Admin.Application.Dto.InvoiceDto
{
    public class UpdateInvoiceStatusDto
    {
        public long InvoiceID { get; set; }
        public FinanceUserRoleEnum InvoiceStatus { set; get; }
    }
}
