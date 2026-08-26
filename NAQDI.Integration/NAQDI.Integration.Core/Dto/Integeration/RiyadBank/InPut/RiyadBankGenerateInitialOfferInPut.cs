namespace CREDIT.Integration.Core.Dto.Integeration.RiyadBank.InPut
{
    public class RiyadBankGenerateInitialOfferInPut
    {
        public RiyadBankHeader Header { get; set; }
        public string ProductCode { get; set; }
        public DateTime GosiTimeStamp { get; set; }
        public string HasRbRelationship { get; set; }
        public string RelationshipName { get; set; }
        public string MilitaryRank { get; set; }
        public string MilitaryRankDescription { get; set; }
        public CustomerDetails CustomerDetails { get; set; }
        public CustomerExpenses CustomerExpenses { get; set; }
        public CustomerSecondaryIncome CustomerSecondaryIncome { get; set; }
        public LoanDetails LoanDetails { get; set; }
    }



    public class CustomerDetails
    {
        public string IdInformation { get; set; }
        public int EducationLevel { get; set; }
        public string MaritalStatus { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string MobilePhoneNumber { get; set; }
        public string Email { get; set; }
        public int City { get; set; }
        public string PostCode { get; set; }
        public int NumberOfDependents { get; set; }
    }

    public class CustomerExpenses
    {
        public decimal FoodExpense { get; set; }
        public decimal HousingExpense { get; set; }
        public decimal Utilities { get; set; }
        public decimal Insurance { get; set; }
        public decimal HealthcareService { get; set; }
        public decimal TransportationExpense { get; set; }
        public decimal EducationExpense { get; set; }
        public decimal DomesticHelp { get; set; }
        public decimal FutureExpense { get; set; }
        public decimal Mps { get; set; }
        public decimal TotalExpenses { get; set; }
    }

    public class CustomerSecondaryIncome
    {
        public string SecondaryIncomeType { get; set; }
        public decimal SecondaryIncomeAmount { get; set; }
        public string SecondaryIncomeFrequency { get; set; }
    }

    public class LoanDetails
    {
        public int PurposeOfLoan { get; set; }
        public int HomeOwnership { get; set; }
        public int ResidentialType { get; set; }
    }

}
