
using NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Funding.Input;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Funding;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NAQDI.AutoLeasing.Core.Dto.Integraion.Funding
{
    public class FundingRequestDto
    {
        public string ReferenceId { get; set; }
        public string ProductTypes { get; set; }
        public string ClientId { get; set; }
        public int ClientIdTypeCode { get; set; }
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
         
        public decimal OtherExpenses { get; set; }
        public int FinancePeriod { set; get; }
        public bool TypeOfSalary { get; set; }
        public string TypeOfDwellingCode { get; set; }
        public int JobSector { get; set; }
        public string SimahReport { get; set; }
        public string QuotationNo { get; set; }
        public decimal VehicleValue { get; set; }
        public string StructureNo { get; set; }
        public byte[] QuotationPDF { get; set; }

        public List<InsurranceDetailDto> InsurranceDetails { set; get; }

        public VehicleInformationDTO VehicleInformation { get; set; }
        public ClientSalary ClientSalary { get; set; }

        public List<AttachmentDto> AttachmentToUploadByClient { set; get; }
    }
}
