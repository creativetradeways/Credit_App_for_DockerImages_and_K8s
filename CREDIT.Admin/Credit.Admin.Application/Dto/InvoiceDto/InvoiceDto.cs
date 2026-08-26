using CREDIT.Auth.Core.Enum;
using CREDIT.Core.Enum;
using System;
namespace NQDI.Admin.Application.Dto
{
	public class InvoiceDto : EntityDto
	{
		public string ReferenceId { get; set; }
		public string ClientId { get; set; }
		public string ProviderName { get; set; }
		public string SerialNo { get; set; }
		public DateTime CreateDate { get; set; }
		public string ServiceRequest { get; set; }
		public string ServiceResponse { get; set; }
		public string FilePath { get; set; }
		public string FileName { get; set; }
		public string ServerIp { get; set; }
		public long ProviderId { get; set; }
		public FinanceUserRoleEnum InvoiceStatus { set; get; }
        public decimal TotalCommissionValue { get; set; }
        public decimal TotalAmountFinancing { get; set; }
        public decimal VatRatio { get; set; }
        public decimal VatValue { get; set; }
    }
}
