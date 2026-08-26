using CREDIT.Core.Enum;


namespace CREDIT.Application.Calculators.SahlCalculator
{
    public class SahlInputDto
    {
        public int InstallmentMonths { get; set; }
        public bool isSaudi { get; set; }
        public JobSectorEnum jobSector { get; set; }
        public decimal totalSalary { get; set; }
        public decimal minSaudiSalary { get; set; }
        public decimal minMuqeemSalary { get; set; }
        //public decimal availableDeductionRatio { get; set; }
        public decimal requestedLoanAmount { get; set; }
        public decimal MortgageObligationsAmount { get; set; }
        public decimal NonMortgageObligationsAmount { get; set; }
        public bool hasMortgageSupport { get; set; }
        public bool hasLoansCommitment { get; set; }
        public DateTime DOB { get; set; }
    }
}
