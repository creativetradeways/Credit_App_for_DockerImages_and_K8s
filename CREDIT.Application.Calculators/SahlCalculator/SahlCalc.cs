using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace CREDIT.Application.Calculators.SahlCalculator
{
    public class SahlCalc
    {
        /*
        ::Process::

        enter:
        DOB تاريخ الميلاد
        IsSaudi
        TotalSalary اجمالي الراتب
        Installment Months عدد شهور الاقساط

        get:
}       MaxTotalDeductionPercentage(): الحد الأقصى لنسبة الاستقطاع الكلية
        MaxPersonalDeductionPercentage(): الحد الأقصى لنسبة الاستقطاع الشخصي
        AvailableDeductionRatioForAllLoans(): المتاح في نسبة الاستقطاع الشهري بالنسبة لجميع القروض
        availableDeductionRatio(): المتاح في نسبة الاستقطاع الشهري بالنسبة للقروض الشخصية 

        FlatRate(): نسبة الربح الثابتة السنوية
        MaxMonthlyInstallment(): القسط الشهري الاعلى
        TotalLoanAmount(): اجمالي التمويل
        MaxLoanAmount(): الحد الأعلى للتمويل 
        TotalProfit(): اجمالي الارباح
        GetMaxLimitForLoanBasedOnJobSectorAndNationality(): الحد الاقصى للتمويل المسموح به لكل وظيفه.

        final result: AvailableLoanAmount(): التمويل المقبول للعميل
         */


        public SahlOutputDto GetOutput(SahlInputDto dto)
        {
            SahlOutputDto output = new SahlOutputDto();
            (decimal totalLoanAmount, decimal availableLoanAmount) availableLoanAmount = AvailableLoanAmount(dto);
            output.AvailableLoanAmount = availableLoanAmount.availableLoanAmount;
            output.MaxLoanAmount = availableLoanAmount.totalLoanAmount;
            output.MonthlyPayment = MonthlyPayment(availableLoanAmount.totalLoanAmount, dto.InstallmentMonths);
            output.AnnualInterest = GetFlatRate(dto.totalSalary);
            output.InterestAmount = InterestAmount(dto.InstallmentMonths, output.AnnualInterest, output.AvailableLoanAmount);
            output.TotalLoanAmount = output.AvailableLoanAmount + output.InterestAmount;
            return output;
        }

        private (decimal totalLoanAmount, decimal availableLoanAmount) AvailableLoanAmount(
            SahlInputDto dto)
        {
            decimal availableDeductionRatio = availableDeductionRatioForPersonalLoan(dto);

            (decimal maxLoanAmount, decimal totalLoanAmount) preliminaryLoan =
                MaxLoanAmount(dto.InstallmentMonths, dto.isSaudi, dto.totalSalary, dto.minSaudiSalary, dto.minMuqeemSalary, availableDeductionRatio);

            decimal totalProfit = TotalProfit(preliminaryLoan.totalLoanAmount, preliminaryLoan.maxLoanAmount);
            decimal maxLoanLimitForJobAndNationality = GetMaxLimitForLoanBasedOnJobSectorAndNationality(dto.jobSector, dto.isSaudi);

            if (preliminaryLoan.maxLoanAmount == 0)
                return (preliminaryLoan.totalLoanAmount ,0);

            if (dto.requestedLoanAmount == 0)
                return (preliminaryLoan.totalLoanAmount, Math.Min(maxLoanLimitForJobAndNationality, MaxAcceptedLoanAmount(preliminaryLoan, maxLoanLimitForJobAndNationality)));

            if (dto.requestedLoanAmount > 0 && dto.requestedLoanAmount <= Math.Min(preliminaryLoan.maxLoanAmount, maxLoanLimitForJobAndNationality))
                return (preliminaryLoan.totalLoanAmount, dto.requestedLoanAmount);

            return (preliminaryLoan.totalLoanAmount, Math.Min(maxLoanLimitForJobAndNationality, preliminaryLoan.maxLoanAmount));

            static decimal MaxAcceptedLoanAmount((decimal maxLoanAmount, decimal totalLoanAmount) maxLoan, decimal maxLoanLimitForJobSector)
            {
                return maxLoan.maxLoanAmount >= maxLoanLimitForJobSector ? maxLoanLimitForJobSector : maxLoan.maxLoanAmount;
            }
        }

        /// <summary>
        /// اجمالي الارباح
        /// </summary>
        /// <param name="loanTermMonths">مدة التمويل (بالاشهر) - Personal Term in months</param>
        /// <param name="interestRate">نسبة الربح الثابتة السنوية Flat Rate</param>
        /// <param name="availableLoan">مبلغ التمويل المتاح</param>
        /// <returns></returns>
        private decimal InterestAmount(decimal loanTermMonths, decimal interestRate, decimal availableLoan)
        {
            return loanTermMonths / 12 * (interestRate / 100) * availableLoan;
        }

        /// <summary>
        /// القسط الشهري 
        /// </summary>
        /// <param name="availableLoan">مبلغ التمويل المتاح</param>
        /// <param name="loanTermMonths">مدة التمويل بالاشهر - Personal Term in months</param>
        /// <returns></returns>
        private decimal MonthlyPayment(decimal availableLoan, decimal loanTermMonths)
        {
            return availableLoan / loanTermMonths;
        }

        /// <summary>
        /// الحد الاقصى للتمويل المسموح به لكل وظيفه.
        /// </summary>
        /// <param name="jobSector"></param>
        /// <param name="isSaudi"></param>
        /// <returns></returns>
        private decimal GetMaxLimitForLoanBasedOnJobSectorAndNationality(JobSectorEnum jobSector, bool isSaudi)
        {
            var key = (
                jobSector,
                IsSaudi: isSaudi);

            return SahlDictionaries.maxLoanLimitsForJobSectors.TryGetValue(key, out decimal amount) ? amount : 0;
        }

        /// <summary>
        /// اجمالي الارباح
        /// </summary>
        /// <param name="maxLoanAmount"> الحد الأعلى للتمويل </param>
        /// <param name="totalLoanAmount">اجمالي التمويل</param>
        /// <returns></returns>
        private decimal TotalProfit(decimal maxLoanAmount, decimal totalLoanAmount)
        {
            return totalLoanAmount - maxLoanAmount;
        }

        /// <summary>
        ///  الحد الأعلى للتمويل 
        /// </summary>
        /// <param name="InstallmentMonths"></param>
        /// <param name="isSaudi"></param>
        /// <param name="totalSalary"></param>
        /// <param name="minSaudiSalary"></param>
        /// <param name="minMuqeemSalary"></param>
        /// <param name="availableDeductionRatio">31.7%: المتاح في نسبة الاستقطاع الشهري بالنسبة للقروض الشخصية </param>
        /// <returns></returns>
        private (decimal maxLoanAmount, decimal totalLoanAmount) MaxLoanAmount(
            int InstallmentMonths,
            bool isSaudi,
            decimal totalSalary,
            decimal minSaudiSalary,
            decimal minMuqeemSalary,
            decimal availableDeductionRatio)
        {
            (decimal maxLoanAmount, decimal totalLoanAmount) result;
            decimal totalLoanAmount = TotalLoanAmount(InstallmentMonths, isSaudi, totalSalary, minSaudiSalary, minMuqeemSalary, availableDeductionRatio);
            decimal flatRate = GetFlatRate(totalSalary);

            try
            {
                result.maxLoanAmount = totalLoanAmount / (1 + (flatRate/100 * InstallmentMonths / 12));
                result.totalLoanAmount = totalLoanAmount;
            }
            catch
            {
                result = (0m, 0m);
            }

            return result;
        }

        /// <summary>
        ///  اجمالي التمويل
        /// </summary>
        /// <param name="InstallmentMonths"></param>
        /// <param name="isSaudi"></param>
        /// <param name="totalSalary"></param>
        /// <param name="minSaudiSalary"></param>
        /// <param name="minMuqeemSalary"></param>
        /// <param name="availableDeductionRatio">31.7%: المتاح في نسبة الاستقطاع الشهري بالنسبة للقروض الشخصية </param>
        /// <returns></returns>
        private decimal TotalLoanAmount(
            int InstallmentMonths,
            bool isSaudi,
            decimal totalSalary,
            decimal minSaudiSalary,
            decimal minMuqeemSalary,
            decimal availableDeductionRatio)
        {
            return InstallmentMonths * MaxMonthlyInstallment(isSaudi, totalSalary, minSaudiSalary, minMuqeemSalary, availableDeductionRatio);
        }

        /// <summary>
        /// القسط الشهري الاعلى
        /// </summary>
        /// <param name="isSaudi"></param>
        /// <param name="totalSalary"></param>
        /// <param name="minSaudiSalary"></param>
        /// <param name="minMuqeemSalary"></param>
        /// <param name="availableDeductionRatio">31.7%: المتاح في نسبة الاستقطاع الشهري بالنسبة للقروض الشخصية </param>
        /// <returns></returns>
        private decimal MaxMonthlyInstallment(
            bool isSaudi,
            decimal totalSalary,
            decimal minSaudiSalary,
            decimal minMuqeemSalary,
            decimal availableDeductionRatio)
        {
            if (isSaudi && totalSalary < minSaudiSalary)
            {
                return 0m;
            }
            else if (!isSaudi && totalSalary < minMuqeemSalary)
            {
                return 0m;
            }
            else
            {
                return availableDeductionRatio > 0.0001m ? totalSalary * availableDeductionRatio : 0m;
            }
        }

        /// <summary>
        /// نسبة الربح الثابتة السنوية
        /// </summary>
        /// <param name="totalSalary"> اجمالي الراتب</param>
        /// <returns></returns>
        private decimal GetFlatRate(decimal totalSalary)
        {
            if (totalSalary < 9999.99m)
                return 10;
            else if (totalSalary < 14999.99m)
                return 9;
            else if (totalSalary >= 14999.99m)
                return 8;
            else
                return 0;
        }

        /// <summary>
        /// المتاح في نسبة الاستقطاع الشهري بالنسبة للقروض الشخصية
        /// </summary>
        /// <returns></returns>
        private decimal availableDeductionRatioForPersonalLoan(SahlInputDto dto)
        {
            // Guard against division by zero
            if (dto.totalSalary <= 0)
                return 0m;

            double maxDeduction = MaxTotalDeductionPercentage(
                dto.isSaudi,
                dto.jobSector,
                dto.MortgageObligationsAmount > 0,
                dto.hasMortgageSupport,
                dto.totalSalary);

            decimal availableDeductionRatioForAllLoans = AvailableDeductionRatioForAllLoans(dto, maxDeduction);
            decimal maxPersonalDeductionPercentage = MaxPersonalDeductionPercentage(dto.isSaudi, dto.jobSector, dto.totalSalary, SahlDictionaries.maxDeductionRatios);
            decimal MortgageObligationsRatio = dto.MortgageObligationsAmount / dto.totalSalary;
            decimal NonMortgageObligationsRatio = dto.NonMortgageObligationsAmount / dto.totalSalary;

            if (MortgageObligationsRatio + NonMortgageObligationsRatio >= Convert.ToDecimal( maxDeduction))
                return 0m;
            else if (availableDeductionRatioForAllLoans > maxPersonalDeductionPercentage)
            {
                decimal result = maxPersonalDeductionPercentage - NonMortgageObligationsRatio;
                return result > 0 ? result : 0m;
            }
            else if (
                availableDeductionRatioForAllLoans <= maxPersonalDeductionPercentage &&
                availableDeductionRatioForAllLoans + NonMortgageObligationsRatio <= maxPersonalDeductionPercentage)
                return availableDeductionRatioForAllLoans > 0 ? availableDeductionRatioForAllLoans : 0m;
            else
            {
                decimal result = maxPersonalDeductionPercentage - NonMortgageObligationsRatio;
                return result > 0 ? result : 0m;
            }

        }

        /// <summary>
        /// المتاح في نسبة الاستقطاع الشهري بالنسبة لجميع القروض
        /// </summary>
        /// <returns></returns>
        private decimal AvailableDeductionRatioForAllLoans(SahlInputDto dto, double maxDeduction)
        {
            // Guard against division by zero
            if (dto.totalSalary <= 0)
                return 0m;

            decimal MortgageObligationsRatio = dto.MortgageObligationsAmount / dto.totalSalary;
            decimal NonMortgageObligationsRatio = dto.NonMortgageObligationsAmount / dto.totalSalary;

            return Math.Max(Convert.ToDecimal(maxDeduction) - MortgageObligationsRatio - NonMortgageObligationsRatio, 0);
        }


        /// <summary>
        /// الحد الأقصى لنسبة الاستقطاع الشخصي
        /// </summary>
        /// <param name="isSaudi"></param>
        /// <param name="jobSector">Job Sector</param>
        /// <param name="salary">اجمالي المرتب</param>
        /// <param name="deductionRules"></param>
        /// <returns></returns>
        private decimal MaxPersonalDeductionPercentage(
            bool isSaudi,
            JobSectorEnum jobSector,
            decimal salary,
            Dictionary<(bool, JobSectorEnum, bool, bool, bool), decimal> deductionRules)
        {
            var key = (
            IsSaudi: isSaudi,
            Sector: jobSector,
            FinancialCommitment: false,
            GovernmentSupport: false,
            Over25kSalary: salary > 25000);

            return deductionRules.TryGetValue(key, out decimal ratio) ? ratio : 0;
        }

        /// <summary>
        /// الحد الأقصى لنسبة الاستقطاع الكلية
        /// </summary>
        /// <param name="isSaudi"></param>
        /// <param name="jobSector">Job Sector</param>
        /// <param name="currentMortgage">تمويل عقاري قائم Current Mortgage</param>
        /// <param name="redf">دعم حكومي</param>
        /// <param name="salary">اجمالي المرتب</param>
        /// <param name="deductionRules"></param>
        /// <returns></returns>
        private double MaxTotalDeductionPercentage(
        bool isSaudi,
        JobSectorEnum jobSector,
        bool currentMortgage,
        bool redf,
        decimal salary)
        {
            //var key = (
            //    IsSaudi: isSaudi,
            //    Sector: jobSector,
            //    FinancialCommitment: financialCommitment,
            //    GovernmentSupport: governmentSupport,
            //    Over25kSalary: salary > 15000
            //);

            //var rule =  deductionRules.TryGetValue(key, out decimal ratio) ? ratio : 0;
            //return rule > 0? rule : 0;

            Dictionary<string, double> values = new Dictionary<string, double>
                {
                    {"O2", 0.65}, {"O3", 0.65}, {"O4", 0.65}, {"O5", 0.65}, {"O7", 0.65},
                    {"P2", 0.55}, {"P3", 0.55}, {"P4", 0.55}, {"P5", 0.55}, {"P7", 0.55},
                    {"Q2", 0.65}, {"Q3", 0.65}, {"Q4", 0.65}, {"Q5", 0.65}, {"Q7", 0.65},
                    {"R2", 0.45}, {"R3", 0.45}, {"R4", 0.45}, {"R5", 0.45},
                    {"S2", 0.52}, {"S3", 0.55}, {"S4", 0.50}, {"S5", 0.55},
                
                    {"O11", 0.65}, {"O12", 0.65}, {"O13", 0.65},
                    {"P11", 0.55}, {"P12", 0.55}, {"P13", 0.55},
                    {"Q11", 0.65}, {"Q12", 0.65}, {"Q13", 0.65},
                    {"R11", 0.45}, {"R12", 0.45}, {"R13", 0.45},
                    {"S11", 0.52}, {"S12", 0.55}, {"S13", 0.50}
                };

            if (isSaudi)
            {
                if (jobSector == JobSectorEnum.Retired && redf && currentMortgage)
                    return values["O2"];
                if (jobSector == JobSectorEnum.Government && redf && currentMortgage)
                    return values["O3"];
                if (jobSector == JobSectorEnum.Private && redf && currentMortgage)
                    return values["O4"];
                if (jobSector == JobSectorEnum.QuasiGovernmental && redf && currentMortgage)
                    return values["O5"];
                if (jobSector == JobSectorEnum.Military && redf && currentMortgage)
                    return values["O7"];

                if (jobSector == JobSectorEnum.Retired && !redf && currentMortgage)
                {
                    if (salary <= 15000) return values["P2"];
                    else return values["Q2"];
                }
                if (jobSector == JobSectorEnum.Government && !redf && currentMortgage)
                {
                    if (salary <= 15000) return values["P3"];
                    else return values["Q3"];
                }
                if (jobSector == JobSectorEnum.Private && !redf && currentMortgage)
                {
                    if (salary <= 15000) return values["P4"];
                    else return values["Q4"];
                }
                if (jobSector == JobSectorEnum.QuasiGovernmental && !redf && currentMortgage)
                {
                    if (salary <= 15000) return values["P5"];
                    else return values["Q5"];
                }
                if (jobSector == JobSectorEnum.Military && !redf && currentMortgage)
                {
                    if (salary <= 15000) return values["P7"];
                    else return values["Q7"];
                }

                if (!redf && !currentMortgage)
                {
                    if (salary <= 25000) return values["R2"];
                    else return values["S2"];
                }
            }
            else // Non-Saudi cases
            {
                if (jobSector == JobSectorEnum.Government && redf && currentMortgage)
                    return values["O11"];
                if (jobSector == JobSectorEnum.Private && redf && currentMortgage)
                    return values["O12"];
                if (jobSector == JobSectorEnum.QuasiGovernmental && redf && currentMortgage)
                    return values["O13"];

                if (jobSector == JobSectorEnum.Government && !redf && currentMortgage)
                {
                    if (salary <= 15000) return values["P11"];
                    else return values["Q11"];
                }
                if (jobSector == JobSectorEnum.Private && !redf && currentMortgage)
                {
                    if (salary <= 15000) return values["P12"];
                    else return values["Q12"];
                }
                if (jobSector == JobSectorEnum.QuasiGovernmental && !redf && currentMortgage)
                {
                    if (salary <= 15000) return values["P13"];
                    else return values["Q13"];
                }

                if (!redf && !currentMortgage)
                {
                    if (salary <= 25000) return values["R11"];
                    else return values["S11"];
                }
            }
            return 0;
        }
    }
}