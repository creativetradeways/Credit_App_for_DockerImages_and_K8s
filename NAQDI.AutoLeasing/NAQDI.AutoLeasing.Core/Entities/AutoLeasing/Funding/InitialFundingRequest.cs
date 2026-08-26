
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Inquiry;
using NAQDI.AutoLeasing.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Funding
{

    [Table(nameof(InitialFundingRequest))]
    public class InitialFundingRequest : Entity
    {
        public string ExternalId { set; get; }
        public string ReferenceId { get; set; }
        public string ProductTypes { get; set; }        
        public string FirstPayment { get; set; }
        public string QuotationNo { get; set; }
        public decimal BaiscMonthlySalary { get; set; }
        public int FinancePeriod { set; get; }
        
        [ForeignKey(nameof(InquiryRequest))]
        public long InquiryRequestId { get; set; }
        public InquiryRequest InquiryRequest { get; set; }
        //public byte[] QuotationPDF { get; set; }

    }
}
