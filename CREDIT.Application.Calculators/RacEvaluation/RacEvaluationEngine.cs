using CREDIT.Application.DTO.Dto.RacCriteria.Input;
using CREDIT.Application.DTO.Dto.RacCriteria.Output;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Entities.Users;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.Simah;
using CREDIT.Integration.Application.Services.Simah;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace CREDIT.Application.Calculators.RacEvaluation
{
    /// <summary>
    /// RAC (Credit Acceptance Criteria) evaluation engine.
    /// Evaluates customer data against provider RAC criteria.
    /// </summary>
    public class RacEvaluationEngine
    {
        /// <summary>
        /// Evaluates a user against RAC criteria.
        /// </summary>
        /// <param name="racCriteria">RAC criteria to evaluate against</param>
        /// <param name="user">User being evaluated</param>
        /// <param name="yakeen">Yakeen data</param>
        /// <param name="dakhlee">Dakhlee data</param>
        /// <param name="simah">SIMAH data</param>
        /// <param name="inquiry">Inquiry request</param>
        /// <returns>RacEvaluationResult with detailed pass/fail for each criterion</returns>
        public static RacEvaluationResult Evaluate(
            RacCriteria racCriteria,
            User user,
            YakeenSaudiOrNonSauidiByNinOutPutDTO yakeen,
            DakhleeResponseModel dakhlee,
            SimahClient simah,
            InquiryRequest inquiry)
        {
            var result = new RacEvaluationResult
            {
                RacCriteriaId = racCriteria.Id,
                IsEligible = true,
                EvaluationDetails = new Dictionary<string, object>()
            };

            // 1. Employment Criteria: Length of Service
            if (racCriteria.LengthOfServiceMonths.HasValue)
            {
                result.LengthOfServiceAccepted = dakhlee.WorkingMonthsAccepted(racCriteria.LengthOfServiceMonths.Value);
                result.IsEligible = result.IsEligible && result.LengthOfServiceAccepted;
                result.EvaluationDetails["LengthOfService"] = new
                {
                    Required = racCriteria.LengthOfServiceMonths.Value,
                    Actual = dakhlee.WorkingMonths,
                    Accepted = result.LengthOfServiceAccepted
                };
            }
            else
            {
                result.LengthOfServiceAccepted = true; // No requirement
            }

            // 2. Employment Criteria: Minimum Salary
            if (racCriteria.MinSalary.HasValue)
            {
                result.MinSalaryAccepted = dakhlee.SalaryIsAccepted(racCriteria.MinSalary.Value);
                result.IsEligible = result.IsEligible && result.MinSalaryAccepted;
                result.EvaluationDetails["MinSalary"] = new
                {
                    Required = racCriteria.MinSalary.Value,
                    Actual = dakhlee.CalculatedNetSalary,
                    Accepted = result.MinSalaryAccepted
                };
            }
            else
            {
                result.MinSalaryAccepted = true; // No requirement
            }

            // 3. Employment Criteria: Basic to Gross Percentage
            if (racCriteria.BasicToGrossPercentage.HasValue && dakhlee.CalculatedGrossSalary > 0)
            {
                decimal basicSalary = dakhlee.CalculatedBasicSalary;
                decimal grossSalary = dakhlee.CalculatedGrossSalary;
                decimal actualPercentage = grossSalary > 0 ? (basicSalary / grossSalary) * 100 : 0;

                result.BasicToGrossAccepted = actualPercentage >= racCriteria.BasicToGrossPercentage.Value;
                result.IsEligible = result.IsEligible && result.BasicToGrossAccepted;
                result.EvaluationDetails["BasicToGrossPercentage"] = new
                {
                    Required = racCriteria.BasicToGrossPercentage.Value,
                    Actual = actualPercentage,
                    Accepted = result.BasicToGrossAccepted
                };
            }
            else
            {
                result.BasicToGrossAccepted = true; // No requirement or insufficient data
            }

            // 4. SIMAH Score Check (simple threshold, no formula)
            if (racCriteria.MinCreditScore.HasValue && simah != null && !string.IsNullOrEmpty(simah.Score))
            {
                // Decrypt score if needed (assuming it's encrypted like other fields)
                string scoreStr = simah.Score;
                if (int.TryParse(scoreStr, out int simahScore))
                {
                    result.SimahScoreAccepted = simahScore >= racCriteria.MinCreditScore.Value;
                    result.IsEligible = result.IsEligible && result.SimahScoreAccepted;
                    result.EvaluationDetails["MinCreditScore"] = new
                    {
                        Required = racCriteria.MinCreditScore.Value,
                        Actual = simahScore,
                        Accepted = result.SimahScoreAccepted
                    };
                }
                else
                {
                    result.SimahScoreAccepted = false;
                    result.IsEligible = false;
                    result.EvaluationDetails["MinCreditScore"] = new
                    {
                        Error = "Unable to parse SIMAH score",
                        Accepted = false
                    };
                }
            }
            else
            {
                result.SimahScoreAccepted = true; // No requirement or no SIMAH data
            }

            // 5. Delinquency Rules Evaluation
            if (!string.IsNullOrEmpty(racCriteria.DelinquencyRules) && simah != null)
            {
                var delinquencyResult = EvaluateDelinquencyRules(racCriteria.DelinquencyRules, simah);
                result.DelinquencyRulesAccepted = delinquencyResult.IsAccepted;
                result.IsEligible = result.IsEligible && result.DelinquencyRulesAccepted;
                result.EvaluationDetails["DelinquencyRules"] = delinquencyResult.Details;
            }
            else
            {
                result.DelinquencyRulesAccepted = true; // No requirement
            }

            // 6. Cheques (Returned Cheques) Check
            if (simah != null)
            {
                int returnedChequesCount = simah.ReturnedChequesCount ?? 0;

                if (!racCriteria.ChequesAllowed)
                {
                    // Cheques not allowed - must have zero returned cheques
                    result.ChequesAccepted = returnedChequesCount == 0;
                }
                else
                {
                    // Cheques allowed - check against max allowed
                    if (racCriteria.MaxReturnedChequesAllowed.HasValue)
                    {
                        result.ChequesAccepted = returnedChequesCount <= racCriteria.MaxReturnedChequesAllowed.Value;
                    }
                    else
                    {
                        result.ChequesAccepted = true; // No limit specified
                    }
                }

                result.IsEligible = result.IsEligible && result.ChequesAccepted;
                result.EvaluationDetails["Cheques"] = new
                {
                    ChequesAllowed = racCriteria.ChequesAllowed,
                    MaxReturnedChequesAllowed = racCriteria.MaxReturnedChequesAllowed,
                    ActualReturnedChequesCount = returnedChequesCount,
                    Accepted = result.ChequesAccepted
                };
            }
            else
            {
                result.ChequesAccepted = true; // No SIMAH data
            }

            // 7. Court Cases Check
            if (simah != null)
            {
                int courtCasesCount = simah.CourtCasesCount ?? 0;

                if (!racCriteria.CourtCasesAllowed)
                {
                    // Court cases not allowed - must have zero active cases
                    result.CourtCasesAccepted = courtCasesCount == 0;
                }
                else
                {
                    // Court cases allowed - check against max allowed
                    if (racCriteria.MaxActiveCourtCases.HasValue)
                    {
                        result.CourtCasesAccepted = courtCasesCount <= racCriteria.MaxActiveCourtCases.Value;
                    }
                    else
                    {
                        result.CourtCasesAccepted = true; // No limit specified
                    }
                }

                result.IsEligible = result.IsEligible && result.CourtCasesAccepted;
                result.EvaluationDetails["CourtCases"] = new
                {
                    CourtCasesAllowed = racCriteria.CourtCasesAllowed,
                    MaxActiveCourtCases = racCriteria.MaxActiveCourtCases,
                    ActualCourtCasesCount = courtCasesCount,
                    Accepted = result.CourtCasesAccepted
                };
            }
            else
            {
                result.CourtCasesAccepted = true; // No SIMAH data
            }

            // 8. Write-off Check
            if (racCriteria.WriteOffAmount.HasValue && simah != null)
            {
                decimal writeOffAmount = simah.WriteOffAmount ?? 0;
                result.WriteOffAccepted = writeOffAmount <= racCriteria.WriteOffAmount.Value;
                result.IsEligible = result.IsEligible && result.WriteOffAccepted;
                result.EvaluationDetails["WriteOff"] = new
                {
                    MaxAllowed = racCriteria.WriteOffAmount.Value,
                    Actual = writeOffAmount,
                    Accepted = result.WriteOffAccepted
                };
            }
            else
            {
                result.WriteOffAccepted = true; // No requirement
            }

            // 9. Max Finance Amount Calculation (tiered rules)
            if (!string.IsNullOrEmpty(racCriteria.MaxFinanceAmountRules) && dakhlee != null)
            {
                var maxFinanceResult = CalculateMaxFinanceAmount(racCriteria.MaxFinanceAmountRules, dakhlee);
                result.MaxFinanceAmountAccepted = maxFinanceResult.IsAccepted;
                result.MaxFinanceAmount = maxFinanceResult.CalculatedAmount;
                result.IsEligible = result.IsEligible && result.MaxFinanceAmountAccepted;
                result.EvaluationDetails["MaxFinanceAmount"] = maxFinanceResult.Details;
            }
            else
            {
                result.MaxFinanceAmountAccepted = true; // No requirement
            }

            return result;
        }

        /// <summary>
        /// Evaluates delinquency rules against SIMAH data.
        /// </summary>
        private static DelinquencyEvaluationResult EvaluateDelinquencyRules(string delinquencyRulesJson, SimahClient simah)
        {
            var result = new DelinquencyEvaluationResult { IsAccepted = true, Details = new List<object>() };

            try
            {
                var rules = JsonConvert.DeserializeObject<List<DelinquencyRuleInput>>(delinquencyRulesJson);
                if (rules == null || !rules.Any())
                {
                    return result; // No rules = accepted
                }

                // Note: We need the full payment status summaries to evaluate time-based rules
                // For now, we'll use the bucket counts from SimahClient
                // In a full implementation, you'd need to store the full DelinquencyBucketData
                // or re-parse the ciSummary strings from the original SIMAH response

                foreach (var rule in rules)
                {
                    int months = ParseTimePeriodToMonths(rule.TimePeriod);
                    int bucket = ParseBucketToNumber(rule.Bucket);
                    int minOccurrences = rule.MinOccurrences.GetValueOrDefault(0);

                    // For now, we'll do a simplified check using bucket counts
                    // A full implementation would need time-based tracking from DelinquencyBucketParser
                    bool rulePassed = EvaluateDelinquencyRule(rule, simah, months, bucket, minOccurrences);
                    
                    result.Details.Add(new
                    {
                        TimePeriod = rule.TimePeriod,
                        Bucket = rule.Bucket,
                        MinOccurrences = minOccurrences,
                        Passed = rulePassed
                    });

                    if (!rulePassed)
                    {
                        result.IsAccepted = false;
                    }
                }
            }
            catch (Exception ex)
            {
                result.IsAccepted = false;
                result.Details.Add(new { Error = $"Failed to parse delinquency rules: {ex.Message}" });
            }

            return result;
        }

        /// <summary>
        /// Evaluates a single delinquency rule.
        /// Uses time-based tracking from DelinquencyBucketParser for accurate evaluation.
        /// </summary>
        private static bool EvaluateDelinquencyRule(DelinquencyRuleInput rule, SimahClient simah, int months, int bucket, int minOccurrences)
        {
            // If we have payment status summaries stored, use time-based evaluation
            if (!string.IsNullOrWhiteSpace(simah.PaymentStatusSummariesJson))
            {
                try
                {
                    var paymentStatusSummaries = JsonConvert.DeserializeObject<List<string>>(simah.PaymentStatusSummariesJson);
                    if (paymentStatusSummaries != null && paymentStatusSummaries.Any())
                    {
                        // Parse the summaries to get time-based bucket data
                        var delinquencyBuckets = DelinquencyBucketParser.ParseDelinquencyBuckets(paymentStatusSummaries);
                        
                        // Get count of occurrences in the specified time period
                        int occurrencesInPeriod = delinquencyBuckets.GetBucketCountInPastMonths(bucket, months);
                        
                        // Rule passes if occurrences are less than or equal to maximum allowed
                        return occurrencesInPeriod <= minOccurrences;
                    }
                }
                catch (Exception ex)
                {
                    // If parsing fails, fall back to simplified check
                    Serilog.Log.Warning($"Failed to parse payment status summaries for time-based evaluation: {ex.Message}");
                }
            }

            // Fallback: Simplified check using bucket counts (ignores time period)
            // This is used when ciSummary data is not available (e.g., old records)
            int? bucketCount = bucket switch
            {
                1 => simah.DelinquencyBucket1Count,
                2 => simah.DelinquencyBucket2Count,
                3 => simah.DelinquencyBucket3Count,
                4 => simah.DelinquencyBucket4PlusCount,
                _ => null
            };

            if (!bucketCount.HasValue)
                return true; // No data = pass (conservative)

            // Simplified: Check if bucket count meets maximum allowed occurrences
            // Note: This ignores the time period, so it's less accurate
            return bucketCount.Value <= minOccurrences;
        }

        /// <summary>
        /// Parses time period string to number of months.
        /// </summary>
        private static int ParseTimePeriodToMonths(string timePeriod)
        {
            if (string.IsNullOrWhiteSpace(timePeriod))
                return 0;

            timePeriod = timePeriod.ToLower().Trim();
            if (timePeriod.Contains("1 month"))
                return 1;
            if (timePeriod.Contains("3 month"))
                return 3;
            if (timePeriod.Contains("6 month"))
                return 6;
            if (timePeriod.Contains("12 month"))
                return 12;

            return 0;
        }

        /// <summary>
        /// Parses bucket string to bucket number.
        /// </summary>
        private static int ParseBucketToNumber(string bucket)
        {
            if (string.IsNullOrWhiteSpace(bucket))
                return 0;

            bucket = bucket.ToLower().Trim();
            if (bucket == "30d" || bucket.Contains("30"))
                return 1; // Bucket 1: 1-30 days
            if (bucket == "60d" || bucket.Contains("60"))
                return 2; // Bucket 2: 31-60 days
            if (bucket == "90d" || bucket.Contains("90"))
                return 3; // Bucket 3: 61-90 days
            if (bucket == "120d" || bucket == "150d" || bucket == "180+" || bucket.Contains("120") || bucket.Contains("150") || bucket.Contains("180"))
                return 4; // Bucket 4+: 91+ days

            return 0;
        }

        /// <summary>
        /// Calculates max finance amount based on tiered rules and customer salary.
        /// </summary>
        private static MaxFinanceAmountResult CalculateMaxFinanceAmount(string maxFinanceRulesJson, DakhleeResponseModel dakhlee)
        {
            var result = new MaxFinanceAmountResult { IsAccepted = true, CalculatedAmount = 0 };

            try
            {
                var rules = JsonConvert.DeserializeObject<List<MaxFinanceAmountRuleInput>>(maxFinanceRulesJson);
                if (rules == null || !rules.Any())
                {
                    result.IsAccepted = true; // No rules = accepted
                    return result;
                }

                decimal customerSalary = dakhlee.CalculatedNetSalary;
                decimal customerBasicSalary = dakhlee.CalculatedBasicSalary;

                // Find matching rule based on salary range
                var matchingRule = rules.FirstOrDefault(r =>
                    r.SalaryFrom.HasValue && r.SalaryTo.HasValue &&
                    customerSalary >= r.SalaryFrom.Value &&
                    customerSalary <= r.SalaryTo.Value);

                if (matchingRule == null)
                {
                    result.IsAccepted = false;
                    result.Details = new { Error = "No matching salary range found in max finance amount rules" };
                    return result;
                }

                // Parse and calculate amount formula
                decimal calculatedAmount = ParseAndCalculateAmountFormula(matchingRule.AmountFormula, customerBasicSalary);
                result.CalculatedAmount = calculatedAmount;
                result.IsAccepted = true;
                result.Details = new
                {
                    MatchingRule = new
                    {
                        SalaryFrom = matchingRule.SalaryFrom,
                        SalaryTo = matchingRule.SalaryTo,
                        Formula = matchingRule.AmountFormula
                    },
                    CustomerSalary = customerSalary,
                    CustomerBasicSalary = customerBasicSalary,
                    CalculatedAmount = calculatedAmount
                };
            }
            catch (Exception ex)
            {
                result.IsAccepted = false;
                result.Details = new { Error = $"Failed to calculate max finance amount: {ex.Message}" };
            }

            return result;
        }

        /// <summary>
        /// Parses and calculates amount formula (e.g., "Basic * 3", "50000").
        /// </summary>
        private static decimal ParseAndCalculateAmountFormula(string formula, decimal basicSalary)
        {
            if (string.IsNullOrWhiteSpace(formula))
                return 0;

            formula = formula.Trim();

            // Check if it's a simple numeric value
            if (decimal.TryParse(formula, out decimal numericValue))
            {
                return numericValue;
            }

            // Check for "Basic * X" pattern
            if (formula.StartsWith("Basic", StringComparison.OrdinalIgnoreCase) ||
                formula.StartsWith("basic", StringComparison.OrdinalIgnoreCase))
            {
                formula = formula.Replace("Basic", "", StringComparison.OrdinalIgnoreCase)
                                 .Replace("basic", "", StringComparison.OrdinalIgnoreCase)
                                 .Trim();

                if (formula.StartsWith("*"))
                {
                    formula = formula.Substring(1).Trim();
                    if (decimal.TryParse(formula, out decimal multiplier))
                    {
                        return basicSalary * multiplier;
                    }
                }
            }

            // If unable to parse, return 0
            return 0;
        }

        #region Helper Classes

        private class DelinquencyEvaluationResult
        {
            public bool IsAccepted { get; set; }
            public List<object> Details { get; set; }
        }

        private class MaxFinanceAmountResult
        {
            public bool IsAccepted { get; set; }
            public decimal CalculatedAmount { get; set; }
            public object Details { get; set; }
        }

        #endregion
    }

    /// <summary>
    /// Result of RAC evaluation.
    /// </summary>
    public class RacEvaluationResult
    {
        public long RacCriteriaId { get; set; }
        public bool IsEligible { get; set; }

        // Individual criterion flags
        public bool MinSalaryAccepted { get; set; }
        public bool LengthOfServiceAccepted { get; set; }
        public bool BasicToGrossAccepted { get; set; }
        public bool SimahScoreAccepted { get; set; }
        public bool ChequesAccepted { get; set; }
        public bool CourtCasesAccepted { get; set; }
        public bool WriteOffAccepted { get; set; }
        public bool MaxFinanceAmountAccepted { get; set; }
        public bool DelinquencyRulesAccepted { get; set; }

        // Calculated values
        public decimal? MaxFinanceAmount { get; set; }

        // Detailed evaluation results (JSON-serializable)
        public Dictionary<string, object> EvaluationDetails { get; set; }
    }
}

