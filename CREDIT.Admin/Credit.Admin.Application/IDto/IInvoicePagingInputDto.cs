using System;
namespace NQDI.Admin.Core.IDto
{
	public interface IInvoicePagingInputDto : IPagingInputDto
	{
        //public int? FinanceProvider { get; set; }
        //public DateTime? FromDate { get; set; }
        //public DateTime? ToDate { get; set; }
        //public string ReferenceID { get; set; }
        //public string InvoiceNumber { get; set; }
        //public string MemberID { get; set; }

        public string email { get; set; }
        public string memberId { get; set; }
    }
}
