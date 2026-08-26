using Credit.Shared.Attributes;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Enum;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Application.DTO.Dto.Inquiry.Input
{
    public class SubmitInquiryInputDto
    {
        public bool IsEmployerAccreditedWithBank { get; set; } = false;
        #region Income
        //[RegularExpression("(0?[1-9]|1\\d|2\\d|3[01])\\-(0?[1-9]|1[0-2])\\-(13|14|15|16|17|18|19|20)\\d{2}$", ErrorMessage = "Date Of Joining Work Format not valid")]
        public string DateOfJoiningWork { get; set; }

        public bool isHijriDateOfJoiningWork { get; set; } = false;


        [StringLength(200), Required]
        [StringValidation]
        public string JobTitle { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Basic Monthly Salary Is Required")]
        public decimal BasicMonthlySalary { get; set; } = 0;

        public decimal HousingAllowance { get; set; } = 0;
        public decimal TransportationAllowance { get; set; } = 0;
        public decimal OtherAllowance { get; set; } = 0;
        public bool HasAdditionalIncome { get; set; }
        public decimal AnnualNetAdditionalIncome { get; set; } = 0;
        public int? SecondaryIncomeTypeId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Job Sector Is Required")]
        public int JobSectorCode { get; set; }
        public int? MilitaryRankCode { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Dwelling Type Is Required")]
        [StringLength(200)]
        [StringValidation]
        public string TypeOfDwellingCode { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Residential Type Is Required")]
        public int? ResidentialTypeId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Social Status Is Required")]
        public int? SocialStatusId { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Education Level Is Required")]
        public int? EducationId { get; set; }

        #endregion

        #region Obligations

        [Required(AllowEmptyStrings = false, ErrorMessage = "Personal Finance Is Required")]
        public decimal PersonalFinance { set; get; } = 0;

        public decimal MonthlyCarObligation { get; set; } = 0;


        [Required(AllowEmptyStrings = false, ErrorMessage = "Mortgage Is Required")]
        public decimal Mortgage { get; set; } = 0;

        public decimal MortgageRedf { get; set; } = 0;
        public bool HasMortgageSupport { get; set; }
        public decimal MonthlySupportAmount { get; set; } = 0;
        public decimal CreditCardsLimit { get; set; } = 0;
        public decimal ConsumerFinance { get; set; } = 0;
        public decimal TotalMonthlyExpenses { get; set; } = 0;

        #endregion

        #region Expenses
        public bool FamilyBreadwinner { get; set; } = false;
        public int NoOfWives { get; set; } = 0;
        public int NoOfOtherDependents { get; set; } = 0;
        public int NoOfChildren { get; set; } = 0;
        public int NoOfDependents { get; set; } = 0;
        public decimal HousingRentalMonthly { get; set; } = 0;
        public decimal FoodBeverageExpenses { get; set; } = 0;
        public decimal EducationExpenses { get; set; } = 0;
        public decimal HealthCareExpenses { get; set; } = 0;
        public decimal ServiceExpenses { get; set; } = 0;
        public decimal TransportationExpenses { get; set; } = 0;
        public decimal InsuranceExpenses { get; set; } = 0;
        public decimal HouseAidExpenses { get; set; } = 0;
        public decimal OtherExpenses { get; set; } = 0;
        public decimal ObligationstoFamilyOrFriends { get; set; } = 0;

        #endregion

        #region Financing

        public decimal LoanAmount { set; get; } = 0;
        public int? PersonalLoansProductTypeId { set; get; }
        public int FinancePeriod { set; get; }

        #endregion

        [Required(AllowEmptyStrings = false, ErrorMessage = "ProductType Id Is Required")]
        public int ProductTypeId { set; get; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Client Id Is Required")]
        [ClientIdValidation]
        [StringLength(200)]
        public string ClientId { set; get; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Client Birthdate Is Required")]
        [DateOfBirthValidation]
        public string ClientDateOfBirth { set; get; }
        public bool isHijriClientDateOfBirth { get; set; } = false;
        //[Required(AllowEmptyStrings = false, ErrorMessage = "Allowances  Is Required")]
        //public decimal Allowances { get; set; } = 0;       

        public bool TypeOfSalary { get; set; }
		public bool Disclaimer { get; set; }

        #region Vehicle

        public int? VehicleModelYear { get; set; }
        public int? VehicleMakerId { get; set; }
        public int? VehicleSupplierId { get; set; }
        public string VehicleSupplierOther { get; set; }
        public int? VehicleMarketPlaceId { get; set; }
        public string VehicleMarketPlaceOther { get; set; }
        public int? VehicleModelId { get; set; }
        public int? VehicleValue { get; set; }
        public string VehicleColor { get; set; }
        public decimal DownPaymentAmount { set; get; } = 0;
        //[Base64Validation]
        //[StringValidation]
        public string QuotationPdf { get; set; }

        [StringValidation]
        [StringLength(200)]
        public string StructureNo { get; set; }

        public string? DriverId { get; set; }
        public string? DriverDOB { get; set; }
        public bool isHijriDriverDOB { get; set; } = false;

        #endregion

        #region Property
        public int? PropertyTypeId { set; get; }
        public int? PropertyCityId { set; get; }
        public string? PropertyCityName { set; get; }
        public int? PropertyLoansTypeCode { set; get; }
        public SourceOfPropertyEnum SourceOfProperty { set; get; }

        [StringValidation]
        [StringLength(200)]
        public string SAQNo { get; set; }


        [RegularExpression("(0?[1-9]|1\\d|2\\d|3[01])\\-(0?[1-9]|1[0-2])\\-(13|14|15|16|17|18|19|20)\\d{2}$", ErrorMessage = "Saq Date Format not valid")]
        public string SAQDate { get; set; }
        public bool isHijriSAQDate { get; set; } = false;
        public decimal PropertyValue { set; get; } = 0;
        
        [StringLength(200)]
        //[Phone0Validation]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "phone number not valid")]
        public string OwnerPhoneNo { get; set; }


        [DateOfBirthValidation]
        [StringLength(200)]
        public string OwnerDOB { get; set; }
        public bool isHijriOwnerDOB { get; set; } = false;

        [StringLength(10)]
        [ClientIdValidation]
        public string OwnerNationalId { get; set; }
        #endregion
        
        
    }
}
