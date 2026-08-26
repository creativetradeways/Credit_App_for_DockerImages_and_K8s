using CREDIT.Auth.Core.Enum;
using System;


namespace NQDI.Admin.Application.Dto
{
    public class CustomerInvoiceDto : EntityDto
    {
        public string Id { get; set; }
        public string InvoiceNumber { get; set; }
        public string OrderID { get; set; }
        public string ClientID { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime IssueDate { get; set; }
        public string Currency { get; set; } = "SAR";
        public string Servicedescription { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal VatRatio { get; set; }
        public decimal VatValue { get; set; }
        public string PaymentMethod { get; set; }
        public string SerialNo { get; set; }
        public string ReferenceId { get; set; }

    }
}
