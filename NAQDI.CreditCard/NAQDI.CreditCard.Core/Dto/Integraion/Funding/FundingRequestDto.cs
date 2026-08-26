using NAQDI.CreditCard.Core.Entities.CreditCard.Funding;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NAQDI.CreditCard.Core.Dto.Integraion.Funding
{
    public class FundingRequestDto
    {
        public string ReferenceId { get; set; }
        public string ProductTypes { get; set; }
        public int ClientIdTypeCode { get; set; }
        public string ClientID { get; set; }
        public string ClientDateOfBirth { get; set; }
        public string ClientIdIssuePlaceCode { get; set; }
        public string ClientIdIssuePlace { get; set; }
        public string ClientIdExpiryDate { get; set; }
        public string FirstNameAr { get; set; }
        public string MiddleNameAr { get; set; }
        public string LastNameAr { get; set; }
        public string FirstNameEn { get; set; }
        public string MiddleNameEn { get; set; }
        public string LastNameEn { get; set; }
        public string NationalityCode { get; set; }
        public string SocialStatusCode { get; set; }
        public string GenderCode { get; set; }
        public decimal BaiscMonthlySalary { get; set; }
        public decimal Allowances { set; get; }
        public decimal Totalcurrentloansdeduction { set; get; }
        public decimal OtherExpenses { set; get; }
        public int FinancePeriod { get; set; }
        public bool TypeOfSalary { get; set; }
        public string TypeOfDwellingCode { get; set; }
        public int JobSector { set; get; }

        [MaxLength]
        public string SimahReport { get; set; }
        public ClientSalary ClientSalary { get; set; }
        public List<FundingRequestAttachment> AttachmentToUploadByClient { get; set; }


        //param for credit card 

        public string CreditCardsProductTypes { get; set; }
    }
}
