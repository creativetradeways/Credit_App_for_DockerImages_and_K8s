using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NAQDI.Core.Dto.Integraion.Funding
{
    public class InitialFundingRequestDto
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
        public decimal Allowances { get; set; }
        public decimal Totalcurrentloansdeduction { get; set; }
        public decimal OtherExpenses { get; set; }
        public int FinancePeriod { set; get; }
        public bool? TypeOfSalary { get; set; }
        public string TypeOfDwellingCode { get; set; } 
        public int JobSector { set; get; }
        [MaxLength]
        public string SimahReport { get; set; }

        //extra param for property loan
        public int PropertyLoansTypeCode { get; set; }
        public int PropertyTypeCode { get; set; }
        public int PropertyCode { get; set; }
        public decimal PropertyValue { get; set; }
        public string OwnerMobileNumber { get; set; }
        
        [MaxLength]
        public string RealEstateDeedDetials { get; set; }
        [MaxLength]
        public string PropertyFile { get; set; }
        [MaxLength]
        public string PropertyPicture { get; set; }

        public ICollection<ContentsOfPropertyDto> ContentsOfProperty { get; set; }
        public ICollection<AdditionalInformationDto> AdditionalInformation { get; set; }
        public ICollection<FeaturesAndAmenitiesDto> FeaturesAndAmenities { get; set; }
        public ICollection<FixturesAndFittingsDto> FixturesAndFittings { get; set; }
        public ICollection<LocationAndNearbyDto> LocationAndNearby { get; set; }
       
    }
}
