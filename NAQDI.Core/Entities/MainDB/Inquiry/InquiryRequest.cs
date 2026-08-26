using CREDIT.Core.Entities.Base;
using CREDIT.Core.Entities. Lookups;
using CREDIT.Core.Entities.CREDIT.Lookups.Credit;
using CREDIT.Core.Entities.CREDIT.Lookups.Property;
using CREDIT.Core.Entities.CREDIT.Lookups.Vehicle;
using CREDIT.Core.Entities. Users;
using CREDIT.Core.Enum;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Core.Utilities;
using System.Globalization;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography;

namespace CREDIT.Core.Entities.Inquiry
{
    [Table(nameof(InquiryRequest), Schema = "Inq")]
    public class InquiryRequest : FullAuditEntity
    {


        public bool IsEmployerAccreditedWithBank { get; set; } = false;


        [StringLength(15)]
        public string ExternalId { set; get; }


        [StringLength(128)]
        [ForeignKey(nameof(User))]
        public string UserId { get; set; }
        public User User { set; get; }


        [ForeignKey(nameof(ProductType))]
        public int ProductTypeId { set; get; }
        public ProductType ProductType { set; get; }

        [StringLength(10)]
        public string ClientId { get; set; }

        [ForeignKey(nameof(ClientIdType))]
        public int ClientIdTypeCode { get; set; }
        public ClientIdType ClientIdType { set; get; }

        [StringLength(10)]
        public string ClientDateOfBirth { get; set; }
        [StringLength(50)]
        public string FirstNameAr { get; set; }
        [StringLength(50)]
        public string MiddleNameAr { get; set; }
        [StringLength(50)]
        public string LastNameAr { get; set; }
        [StringLength(50)]
        public string FirstNameEn { get; set; }

        [StringLength(50)]
        public string LastNameEn { get; set; }
        [StringLength(50)]
        public string MiddleNameEn { get; set; }

        [StringLength(10)]
        public string NationalityCode { get; set; }
        [StringLength(1)]
        public string GenderCode { get; set; }

        #region Income
        public string JobTitle { get; set; }
        public DateTime DateOfJoiningWork { get; set; }
        public decimal BasicMonthlySalary { get; set; } = 0;
        //public decimal Allowances { get; set; } = 0;


        [ForeignKey(nameof(JobSector))]
        public int? JobSectorCode { get; set; }
        public JobSector JobSector { set; get; }


        [ForeignKey(nameof(MilitaryJobTitle))]
        public int? MilitaryRankCode { get; set; }
        public MilitaryJobTitle MilitaryJobTitle { get; set; }


        [ForeignKey(nameof(DwellingType))]
        public int TypeOfDwellingCode { get; set; }
        public DwellingType DwellingType { get; set; }


        public decimal HousingAllowance { get; set; } = 0;
        public decimal TransportationAllowance { get; set; } = 0;
        public decimal OtherAllowance { get; set; } = 0;

        #endregion


        public decimal PersonalFinance { set; get; } = 0;
        public bool TypeOfSalary { get; set; }


        [StringLength(50)]
        public string CompanyName { get; set; }

        [StringLength(50)]
        public string JobPosition { get; set; }

        public bool? EmployeeStatus { get; set; }
        [StringLength(3)]

        public string ClientIdIssuePlaceCode { get; set; }

        [StringLength(50)]
        public string ClientIdIssuePlace { get; set; }

        [StringLength(10)]
        public string ClientIdExpiryDate { get; set; }


        #region Obligations
        public decimal Mortgage { set; get; } = 0;
        public bool HasMortgageSupport { get; set; }
        public decimal MonthlyCarObligation { get; set; } = 0;
        public decimal CreditCardsLimit { get; set; } = 0;
        public decimal MonthlySupportAmount { get; set; } = 0;
        public decimal ConsumerFinance { get; set; } = 0;
        public bool HasAdditionalIncome { get; set; }
        public decimal AnnualNetAdditionalIncome { get; set; } = 0;
        public decimal MortgageRedf { get; set; } = 0;

        #endregion

        #region Expenses
        public bool FamilyBreadwinner { get; set; }
        public int NoOfWives { get; set; }
        public int NoOfOtherDependents { get; set; }
        public decimal HousingRentalMonthly { get; set; }
        public decimal FoodBeverageExpenses { get; set; }
        public decimal EducationExpenses { get; set; }
        public decimal HealthCareExpenses { get; set; }
        public decimal ServiceExpenses { get; set; }

        public int NoOfChildren { get; set; }
        public int NoOfDependents { get; set; }
        public decimal TransportationExpenses { get; set; }
        public decimal InsuranceExpenses { get; set; }
        public decimal HouseAidExpenses { get; set; }
        public decimal OtherExpenses { get; set; }
        public decimal ObligationstoFamilyOrFriends { get; set; }

        public decimal TotalMonthlyExpenses { get; set; } = 0;

        #endregion

        public int FinancePeriod { set; get; }


        #region Prs
        public DateTime FirstPayment { get; set; }


        [ForeignKey(nameof(PersonalLoansProduct))]
        public int? PersonalLoansProductTypeId { set; get; }
        public PersonalLoansProduct PersonalLoansProduct { get; set; }

        public decimal LoanAmount { set; get; } = 0;
        public decimal DownPaymentAmount { set; get; } = 0;

        #endregion

        #region Vcl        

        public int? VehicleModelYear { get; set; }
        public decimal VehicleValue { get; set; } = 0;
        public string QuotationPdf { get; set; }
        public string StructureNo { get; set; }

        [ForeignKey(nameof(VehicleMaker))]
        public int? VehicleMakerId { get; set; }
        public VehicleMaker VehicleMaker { get; set; }


        [ForeignKey(nameof(VehicleModel))]
        public int? VehicleModelId { get; set; }
        public VehicleModel VehicleModel { get; set; }


        [ForeignKey(nameof(VehicleSupplier))]
        public int? VehicleSupplierId { get; set; }
        public string VehicleSupplierOther { get; set; }
        public VehicleSupplier VehicleSupplier { get; set; }


        [ForeignKey(nameof(VehicleMarketPlace))]
        public int? VehicleMarketPlaceId { get; set; }
        public string VehicleMarketPlaceOther { get; set; }
        public VehicleMarketPlace VehicleMarketPlace { get; set; }
        public string VehicleColor { get; set; }

        #endregion

        #region Crd

        [ForeignKey(nameof(CreditCardsProduct))]
        public int? CreditCardsProductTypeId { set; get; }
        public CreditCardsProduct CreditCardsProductType { set; get; }
        #endregion

        #region Prp
        [ForeignKey(nameof(PropertyLoansProduct))]
        public int? PropertyLoansProductTypeId { set; get; }
        public PropertyLoansProduct PropertyLoansProduct { get; set; }

        public SourceOfPropertyEnum SourceOfProperty { get; set; }
        public string SAQNo { get; set; }
        public string SAQDate { get; set; }
        public decimal PropertyValue { set; get; } = 0;
        public string OwnerPhoneNo { get; set; }
        public string OwnerDOB { get; set; }
        public string OwnerNationalId { get; set; }
        public long? BlackListServiceRequestId { get; set; }
        public long? YakeenId { get; set; }

        #endregion

                
        [ForeignKey(nameof(SocialStatus))]
        public int? SocialStatusId { get; set; }
        public SocialStatus SocialStatus { set; get; }
        
        
        [ForeignKey(nameof(Education))]
        public int? EducationId { get; set; }
        public Education Education { get; set; }


        [ForeignKey(nameof(ResidentialType))]
        public int? ResidentialTypeId { get; set; }
        public ResidentialType ResidentialType { get; set; }


        [ForeignKey(nameof(SecondaryIncomeType))]
        public int? SecondaryIncomeTypeId { get; set; }
        public SecondaryIncomeType SecondaryIncomeType { get; set; }


        #region public Methods - Behaviour

        public bool FinancePeriodAccepted(int minFinancingPeriodMonths, int maxFinancingPeriodMonths)
        {
            //bool isValid = false;
            ////if (ProductTypeId == (int)ProductTypeEnum.PersonalLoan || ProductTypeId == (int)ProductTypeEnum.AutoLeasing)
            //{
            //    isValid = FinancePeriod >= minFinancingPeriodMonths && FinancePeriod <= maxFinancingPeriodMonths;
            //    if (!isValid)
            //    Serilog.Log.Warning("Finance Period not Accepted");
            //}


            // return isValid;
            bool isValid = false;
            if (ProductTypeId == (int)ProductTypeEnum.PersonalLoan || ProductTypeId == (int)ProductTypeEnum.AutoLeasing)
            {
                isValid = FinancePeriod >= minFinancingPeriodMonths && FinancePeriod <= maxFinancingPeriodMonths;
                if (!isValid)
                    Serilog.Log.Warning("Finance Period not Accepted");
            }
            else if (ProductTypeId == (int)ProductTypeEnum.PropertyLoan)
            {
                isValid = FinancePeriod * 12 >= minFinancingPeriodMonths && FinancePeriod * 12 <= maxFinancingPeriodMonths;
                if (!isValid)
                    Serilog.Log.Warning("Finance Period not Accepted");
            }

            return isValid;
        }

        public bool WorkingMonthsAccepted(DateTime joinDate, int minWorkingMonths)
        {
            bool isValid = DateTime.Now.Subtract(joinDate).TotalDays >= minWorkingMonths * 30;

            if (!isValid)
                Serilog.Log.Warning("Working Months not Accepted: " + "joinDate: " + joinDate.ToString() + " minWorkingMonths: " + minWorkingMonths);
            return isValid;
        }

        public bool LoanAmountAccepted(decimal minLoanAmount, decimal maxLoanAmount)
        {
            bool isValid = false;
            if (ProductTypeId == (int)ProductTypeEnum.PersonalLoan)
            {
                isValid = LoanAmount >= minLoanAmount && LoanAmount <= maxLoanAmount;
                Serilog.Log.Warning("PersonalLoan LoanAmount: " + LoanAmount);
            }
            else if (ProductTypeId == (int)ProductTypeEnum.AutoLeasing)//todo: this prop should be sent from front && QuotationMethod = 2)
            {
               if(VehicleValue>0)
                
                isValid = VehicleValue >= minLoanAmount && VehicleValue <= maxLoanAmount;
               else
                    isValid = LoanAmount >= minLoanAmount && LoanAmount <= maxLoanAmount;
                Serilog.Log.Warning("AutoLeasing VehicleValue: " + (VehicleValue > 0 ? VehicleValue.ToString() : LoanAmount.ToString()));
            }
            //todo: need to get vehicle value from market place
            else if (ProductTypeId == (int)ProductTypeEnum.PropertyLoan)
            {
                isValid = PropertyValue >= minLoanAmount && PropertyValue <= maxLoanAmount;
                Serilog.Log.Warning("PropertyLoan PropertyValue: " + PropertyValue);
            }
            //todo: need to get property value from market
            //todo: get credit card value
            if (!isValid)
                Serilog.Log.Warning("Loan Amount not Accepted: " + "minLoanAmount: " + minLoanAmount.ToString() + " maxLoanAmount: " + maxLoanAmount);
            return isValid;
        }

        /// <summary>
        /// for eithr Gov or Gosi Employee
        /// </summary>
        /// <param name="minSalary"> provider's credit assessment min accepted salary</param>
        /// <returns></returns>
        public bool SalaryIsAccepted(decimal minSalary)
        {
            bool isValid = false;
            isValid = BasicMonthlySalary + HousingAllowance + TransportationAllowance + OtherAllowance >= minSalary;

            if (!isValid)
                Serilog.Log.Warning("Salary not Accepted");

            return isValid;
        }

        public bool DprAccepted(decimal dpr)
        {
            return PersonalFinance / (BasicMonthlySalary + HousingAllowance + TransportationAllowance + OtherAllowance) < dpr / 100;
        }

        public int GetAge()
        {
            return Age.CalculateAgeYears(Age.ConvertStringToDate_dd_MM_yyyy(ClientDateOfBirth));
        }

        public decimal CalcExpencesPercentage(
            decimal netSalary, decimal grossSalary, out decimal totalMonthlyExpenses)
        {
            int noOfDependents = CalcNoOfDependants();
            decimal housingRentalMonthly = HousingRentalMonthly;
            decimal foodBeverageExpenses = CalcFoodBeverageExpenses(netSalary, noOfDependents);
            decimal educationExpenses = CalcEducationExpenses(netSalary, noOfDependents);
            decimal healthExpenses = CalcHealthExpenses(netSalary, noOfDependents);
            decimal serviceExpenses = CalcServiceExpenses(netSalary);
            decimal transportationExpenses = CalcTransportationExpenses(netSalary);

            totalMonthlyExpenses = housingRentalMonthly + foodBeverageExpenses +
                educationExpenses + healthExpenses + serviceExpenses + transportationExpenses +
                InsuranceExpenses + HouseAidExpenses + OtherExpenses + ObligationstoFamilyOrFriends;

            return totalMonthlyExpenses / netSalary;// totalMonthlyExpenses < 500 ? 500 / grossSalary : totalMonthlyExpenses / grossSalary;
        }


        #endregion

        #region private Methods

        private decimal CalcServiceExpenses(decimal netSalary)
        {
            decimal estimatedValue = netSalary * 0.07m;
            if (ServiceExpenses > estimatedValue)
                return ServiceExpenses;
            else
                return estimatedValue;
        }
        private decimal CalcTransportationExpenses(decimal netSalary)
        {
            decimal estimatedValue = netSalary * 0.07m;
            if (TransportationExpenses > estimatedValue)
                return TransportationExpenses;
            else
                return estimatedValue;
        }

        private int CalcNoOfDependants()
        {
            return NoOfWives + NoOfChildren + NoOfOtherDependents + 1;
        }

        private decimal CalcFoodBeverageExpenses(decimal netSalary, int noOfDependents)
        {
            decimal calculatedValue = (noOfDependents * 0.015m + 0.0985m) * netSalary;
            decimal newValue = calculatedValue < FoodBeverageExpenses ? FoodBeverageExpenses : calculatedValue;
            return newValue;
        }

        private decimal CalcEducationExpenses(decimal netSalary, int noOfDependents)
        {
            decimal calculatedEducationExpenses = (noOfDependents * 0.005m) + (0.005m * netSalary);
            return calculatedEducationExpenses < EducationExpenses ? EducationExpenses : calculatedEducationExpenses;
        }
        private decimal CalcHealthExpenses(decimal netSalary, int noOfDependents)
        {
            decimal calculatedEducationExpenses = (noOfDependents * 0.005m) + (0.005m * netSalary);
            return calculatedEducationExpenses < HealthCareExpenses ? HealthCareExpenses : calculatedEducationExpenses;
        }

        #endregion
    }
    public class RBDataModels
    {
        public int Education { get; set; }
        public string SocialStatus { get; set; }
        public string SecondaryIncomeType { get; set; }
        public int MilitaryRank { get; set; }
        public string MilitaryRankDescription { get; set; }


    }
}
