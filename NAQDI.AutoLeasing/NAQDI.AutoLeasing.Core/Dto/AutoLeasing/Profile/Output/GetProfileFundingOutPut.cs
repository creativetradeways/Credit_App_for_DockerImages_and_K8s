using NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Funding.Output;
using NAQDI.AutoLeasing.Core.Entities.AutoLeasing.Lookups;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Profile.Output
{
    public class GetProfileFundingOutPut : GetFundingOutput
    {
        public ProfileQuotationInquiryOutPut InquiryOutPut { get; set; }
    }

    public class ProfileQuotationInquiryOutPut
    {
        public string ExternalId { set; get; }
        public string ClientId { get; set; }
        public string ClientDateOfBirth { get; set; }
        public string FirstNameAr { get; set; }
        public string MiddelNameAr { get; set; }
        public string LastNameAr { get; set; }
        public string FirstNameEn { get; set; }
        public string LastNameEn { get; set; }
        public string MiddelNameEn { get; set; }
        public string NationalityCode { get; set; }
        public string GenderCode { get; set; }
        public decimal? BaiscMonthlySalary { get; set; }
        public decimal? Allowances { get; set; }
        public decimal? OtherExpenses { set; get; }
        public bool? TypeOfSalary { get; set; }
        public int? JobSectorCode { get; set; }
        public int? EducationCode { get; set; }
        public int? SocialStatusCode { get; set; }
        public string CompanyName { get; set; }
        public string JobPosition { get; set; }
        public bool? EmployeeStatus { get; set; }
        public string ClientIdIssuePlaceCode { get; set; }
        public string ClientIdIssuePlace { get; set; }
        public string ClientIdExpiryDate { get; set; }
        public int? TypeOfDwellingCode { get; set; }
        public DateTime FirstPayment { get; set; }
        public int? PersonalLoansProductTypeId { set; get; }
        public decimal? Totalcurrentloansdeduction { set; get; }

        public int VehicleModelYear { get; set; }

        public int VehicleMakerId { get; set; }

        public int VehicleModelId { get; set; }

        public decimal VehicleValue { get; set; }
        public string StructureNo { get; set; }
        public int FinancePeriod { get; set; }

    }
}
