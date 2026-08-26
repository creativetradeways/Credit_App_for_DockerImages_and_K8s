using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities. Inquiry;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities. Users;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Core.Entities. Funding
{

    [Table(nameof(InitialFundingRequest), Schema = "Fnd")]
    public class InitialFundingRequest : Entity
    {
        public string ExternalId { set; get; }
        public string ReferenceId { get; set; }

        public string UserId { set; get; }        


        [ForeignKey(nameof(InquiryRequest))]
        public long InquiryRequestId { get; set; }
        public InquiryRequest InquiryRequest { get; set; }

        public int FinancePeriod { get; set; }
        public long SimahClientId { get; set; }

        
        [ForeignKey(nameof(ProductType))]
        public int ProductTypeId { set; get; }
        public ProductType ProductType { set; get; }


        #region Vcl
        public decimal BaiscMonthlySalary { get; set; }
        public string FirstPayment { get; set; }
        public string QuotationNo { get; set; }

        #endregion

        #region Crd
        public string ProductTypes { get; set; }
        public decimal LoanAmount { get; set; }
        public int CreditCardsProductTypId { get; set; }
        #endregion

        #region Prp
        public int JobSector { set; get; }
        public string SimahReport { get; set; }

        #endregion
    }
}
