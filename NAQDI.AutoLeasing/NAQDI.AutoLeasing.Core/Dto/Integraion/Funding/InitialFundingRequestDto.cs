using NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Funding.Input;
using System.Collections.Generic;

namespace NAQDI.AutoLeasing.Core.Dto.Integraion.Funding
{
    public class InitialFundingRequestDto
    {
        public string ReferenceId { get; set; }
        public string ProductTypes { get; set; }
        public int ClientIdTypeCode { get; set; }
        public string ClientId { get; set; }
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
        public decimal Allowances { get; set; }

        public decimal Totalcurrentloansdeduction { get; set; }
        public decimal OtherExpenses { get; set; }
        public int FinancePeriod { set; get; }
        public bool TypeOfSalary { get; set; }
        public string TypeOfDwellingCode { get; set; }
        public int JobSector { get; set; }
        public string SimahReport { get; set; }

        //for vhecile
        public string QuotationNo { get; set; }
        public decimal VehicleValue { get; set; }
        public string StructureNo { get; set; }
        public byte[] QuotationPDF { get; set; }
        public List<InsurranceDetailDto> InsurranceDetails { set; get; }
        public VehicleInformationDTO VehicleInformation { get; set; } 

    }
}
