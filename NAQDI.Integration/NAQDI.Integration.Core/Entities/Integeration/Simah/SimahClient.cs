using CREDIT.Integration.Core.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace CREDIT.Integration.Core.Entities.Integeration.Simah
{
    [Table(nameof(SimahClient), Schema = "Intg")]
    public class SimahClient : FullAuditEntity
    {
        public string ClientId { get; set; }        
        public bool IsExpired { get; set; }

        public string PersonalLoan { get; set; } = "0";
        public string PropertyLoan { get; set; } = "0";
        public string CreditCardLoan { get; set; } = "0";
        public string AutoleaseLoan { get; set; } = "0";

        public string PersonalLoanOutstading { get; set; } = "0";
        public string PropertyLoanOutstading { get; set; } = "0";
        public string CreditCardLoanOutstading { get; set; } = "0";
        public string AutoleaseLoanOutstading { get; set; } = "0";
        public string InsuranceOutstading { get; set; } = "0";
        public string ServicesOutstading { get; set; } = "0";
        public string ChecksOutstading { get; set; } = "0";
        public string OtherFinancialOutstading { get; set; } = "0";
        public string Score { get; set; } = "0";
        public string TotalLiablilites { get; set; } = "0";
        public string TotalOutstanding { get; set; } = "0";
        public string BuyNowPayLater { get; set; } = "0";
        public string TelecomOutstading { get; set; } = "0";

        // RAC Evaluation Fields - Added for Credit Acceptance Criteria evaluation
        // Credit Score Date
        public DateTime? ScoreDate { get; set; } // Date when the credit score was calculated/retrieved

        // Delinquency Bucket Counts (time-based tracking for RAC delinquency rules)
        public int? DelinquencyBucket1Count { get; set; } // Count of accounts in 1-30 days past due
        public int? DelinquencyBucket2Count { get; set; } // Count of accounts in 31-60 days past due
        public int? DelinquencyBucket3Count { get; set; } // Count of accounts in 61-90 days past due
        public int? DelinquencyBucket4PlusCount { get; set; } // Count of accounts in 91+ days past due

        // Delinquency Balance
        public decimal? CurrentDelinquentBalance { get; set; } // Total current delinquent balance from summaryInfo.summCurrentDelinquentBalance

        // Bounced Cheques (Returned Cheques)
        public int? ReturnedChequesCount { get; set; } // Count of bounced cheques not fully settled (status != "FS")
        public decimal? BouncedChequesOutstandingBalance { get; set; } // Total outstanding balance of bounced cheques

        // Court Cases (Judgments)
        public int? CourtCasesCount { get; set; } // Count of court judgments not executed (status == "NOTEX")
        public decimal? CourtCasesOutstandingBalance { get; set; } // Total outstanding balance of court cases

        // Write-off
        public decimal? WriteOffAmount { get; set; } // Total write-off amount from primaryDefaults (pDefOutstandingBalance)

        // Payment Status Summaries (ciSummary) - stored as JSON for time-based bucket evaluation
        public string PaymentStatusSummariesJson { get; set; } // JSON array of ciSummary strings (24 chars each)

        // Employment Type - Determined from Simah employer data to select correct Dakhlee service
        public bool? IsGovernment { get; set; } // true = Government service, false/null = GOSI service
    }
}
