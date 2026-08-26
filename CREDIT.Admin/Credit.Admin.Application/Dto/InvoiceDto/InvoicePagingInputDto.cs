
using CREDIT.Core.Dto.NQDI;
using NQDI.Admin.Core.IDto;
using System;

namespace NQDI.Admin.Application.Dto.Notification
{
	public class InvoicePagingInputDto : PagingInput, IInvoicePagingInputDto
	{
		//public int? FinanceProvider { get; set; }
		//public DateTime? FromDate { get; set; }
		//public DateTime? ToDate { get; set; }
		//public string ReferenceID { get; set; }
		//public string InvoiceNumber { get; set; }
		//public string MemberID { get; set; }

		//Added for Mock
		public string email { get; set; }
		public string memberId { get; set; }

	}
}
