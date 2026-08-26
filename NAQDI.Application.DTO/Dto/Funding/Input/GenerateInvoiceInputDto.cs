using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Application.DTO.Dto.Funding.Input
{
    public class GenerateInvoiceInputDto
    {
        public DateTime CreationDate { set; get; }
        public string SerialNo { set; get; }
        public string ProviderNameAr { set; get; }
        public string ProviderNameEn { set; get; }
        public string Address { set; get; }
        public string CrNumber { set; get; }
        public string VatNumber { set; get; }
        public string ProductName { set; get; }
        public string ClientId { set; get; }
        public decimal TotalAmount { set; get; }
        public string QRCode { get; set; }
        public decimal Fees { get; set; }
        public decimal LoanAmount { get; set; }
    }
}
