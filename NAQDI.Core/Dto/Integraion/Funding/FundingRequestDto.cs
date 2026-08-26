using CREDIT.Core.Entities. Funding;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CREDIT.Core.Dto.Integraion.Funding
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
        public string ClientEmailAddress { get; set; }
        public string IBAN { get; set; }

        public string FirstNameAr { get; set; }
        public string MiddleNameAr { get; set; }
        public string LastNameAr { get; set; }
        public string FirstNameEn { get; set; }
        public string MiddleNameEn { get; set; }
        public string LastNameEn { get; set; }
        public string NationalityCode { get; set; }
        public string SocialStatusCode { get; set; }
        public string GenderCode { get; set; }
        public int FinancePeriod { get; set; }
        public bool TypeOfSalary { get; set; }
      //  public string TypeOfDwellingCode { get; set; }
        public decimal? OtherExpenses { get; set; }
        public int JobSector { set; get; }
        public ClientSalary ClientSalary { get; set; }
        
        public List<AttachmentDto> AttachmentToUploadByClient { get; set; }
        public long SimahClientId { get; set; }


        #region  extra params for PL
        public decimal LoanAmount { get; set; }
        public int? PersonalLoansProductTypes { get; set; }
        #endregion


        #region extra params for Crd
        public string CreditCardsProductTypes { get; set; }
        #endregion

        #region extra params for VCL
        public string QuotationNo { get; set; }
        public decimal VehicleValue { get; set; }
        public string StructureNo { get; set; }
        public byte[] QuotationPDF { get; set; }
        public List<InsurranceDetailDto> InsurranceDetails { set; get; }
        public VehicleInformationDTO VehicleInformation { get; set; }
        #endregion


        #region extra params for Property loans
        public int PropertyLoansProductTypeId { get; set; }
        public int PropertyTypeCode { get; set; }
        public int PropertyCode { get; set; }
        public decimal PropertyValue { get; set; }
        public string OwnerMobileNumber { get; set; }
        [MaxLength]
        public string RealEstateDeedDetials { get; set; }
        public ICollection<ContentsOfPropertyDto> ContentsOfProperty { get; set; }
        public ICollection<AdditionalInformationDto> AdditionalInformation { get; set; }
        public ICollection<FeaturesAndAmenitiesDto> FeaturesAndAmenities { get; set; }
        public ICollection<FixturesAndFittingsDto> FixturesAndFittings { get; set; }
        public ICollection<LocationAndNearbyDto> LocationAndNearby { get; set; }

        public string PropertyFile { get; set; }

        [MaxLength]
        public string PropertyPicture { get; set; }
        #endregion



        public int? EducationId { get; set; }
        public int? SocialStatusId { get; set; }
        public int? SecondaryIncomeTypeId { get; set; }

        public bool FamilyBreadwinner { get; set; }
        public int? NoOfWives { get; set; }
        public int? NoOfOtherDependents { get; set; }
        public decimal? HousingRentalMonthly { get; set; }
        public decimal? FoodBeverageExpenses { get; set; }
        public decimal? EducationExpenses { get; set; }
        public decimal? HealthCareExpenses { get; set; }
        public decimal? ServiceExpenses { get; set; }

        public int? NoOfChildren { get; set; }
        public int? NoOfDependents { get; set; }
        public decimal? TransportationExpenses { get; set; }
        public decimal? InsuranceExpenses { get; set; }
        public decimal? HouseAidExpenses { get; set; }

        public decimal? ObligationstoFamilyOrFriends { get; set; }

        public decimal? TotalMonthlyExpenses { get; set; } = 0;
        public int? AnnualNetAdditionalIncome { get; set; } = 0;
        public int? PersonalLoansProductTypeId { set; get; }
        public int TypeOfDwellingCode { get; set; }
        public int? ResidentialTypeId { get; set; }
        public int? MilitaryRankCode { get; set; } = 0;
    }
}
