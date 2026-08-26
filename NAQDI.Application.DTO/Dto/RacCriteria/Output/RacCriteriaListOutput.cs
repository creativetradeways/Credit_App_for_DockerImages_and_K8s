namespace CREDIT.Application.DTO.Dto.RacCriteria.Output
{
    public class RacCriteriaListOutput
    {
        public long Id { get; set; }
        public int JobSectorId { get; set; }
        public string JobSectorName { get; set; }
        public bool IsSaudi { get; set; }
        public int ProductTypeId { get; set; }
        public string ProductTypeName { get; set; }

        // Employment Criteria
        public int? LengthOfServiceMonths { get; set; }
        public decimal? MinSalary { get; set; }
        public decimal? BasicToGrossPercentage { get; set; }

        // Cheques (Returned Cheques)
        public bool ChequesAllowed { get; set; }

        // Court Cases
        public bool CourtCasesAllowed { get; set; }

        // Write-off
        public decimal? WriteOffAmount { get; set; }

        // Credit Score
        public int? MinCreditScore { get; set; }

        // Version tracking
        public int Version { get; set; }
        public bool IsActive { get; set; }
    }
}

