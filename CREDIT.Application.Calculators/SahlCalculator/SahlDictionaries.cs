using CREDIT.Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Application.Calculators.SahlCalculator
{
    public class SahlDictionaries
    {
        public static readonly decimal minSaudiSalary = 3000;
        public static readonly decimal minMuqeemSalary = 2000;

        public static readonly Dictionary<(bool, JobSectorEnum, bool, bool, bool), decimal> maxDeductionRatios
            = new Dictionary<(bool IsSaudi, JobSectorEnum Sector, bool FinancialCommitment, bool GovernmentSupport, bool Over25kSalary), decimal>
{
    // MaxTotalDeductionPercentage rules
    { (true, JobSectorEnum.Retired, true, true, false), 0.65m },  // O2
    { (true, JobSectorEnum.Government, true, true, false), 0.65m },  // O3
    { (true, JobSectorEnum.Private, true, true, false), 0.65m },  // O4
    { (true, JobSectorEnum.QuasiGovernmental, true, true, false), 0.65m },  // O5
    { (true, JobSectorEnum.Military, true, true, false), 0.65m },  // O7
    { (true, JobSectorEnum.Retired, false, true, false), 0.55m },  // P2
    { (true, JobSectorEnum.Government, false, true, false), 0.55m },  // P3
    { (true, JobSectorEnum.Private, false, true, false), 0.55m },  // P4
    { (true, JobSectorEnum.QuasiGovernmental, false, true, false), 0.55m },  // P5
    { (true, JobSectorEnum.Military, false, true, false), 0.55m },  // P7
    { (true, JobSectorEnum.Retired, false, true, true), 0.65m },  // Q2
    { (true, JobSectorEnum.Government, false, true, true), 0.65m },  // Q3
    { (true, JobSectorEnum.Private, false, true, true), 0.65m },  // Q4
    { (true, JobSectorEnum.QuasiGovernmental, false, true, true), 0.65m },  // Q5
    { (true, JobSectorEnum.Military, false, true, true), 0.65m },  // Q7

    // CalculateC29 rules
    { (true, JobSectorEnum.Retired, false, false, false), 0.45m },  // R2
    { (true, JobSectorEnum.Government, false, false, false), 0.45m },  // R3
    { (true, JobSectorEnum.Private, false, false, false), 0.45m },  // R4
    { (true, JobSectorEnum.QuasiGovernmental, false, false, false), 0.45m },  // R5
    { (true, JobSectorEnum.Military, false, false, false), 0.45m },  // R7
    { (false, JobSectorEnum.Government, false, false, false), 0.45m },  // R11
    { (false, JobSectorEnum.Private, false, false, false), 0.45m },  // R12
    { (false, JobSectorEnum.QuasiGovernmental, false, false, false), 0.45m },  // R13
    { (false, JobSectorEnum.Retired, false, false, true), 0.45m },  // S11
        };

        public static readonly Dictionary<(JobSectorEnum, bool), decimal> maxLoanLimitsForJobSectors =
    new Dictionary<(JobSectorEnum, bool), decimal>
{
           { (JobSectorEnum.Retired , true), 1500000m},
           { (JobSectorEnum.Government, true), 3000000m},
           { (JobSectorEnum.Private, true), 3000000m},
           { (JobSectorEnum.QuasiGovernmental, true), 3000000m},
           { (JobSectorEnum.Military, true), 3000000m },

           { (JobSectorEnum.Government, false), 800000m},
           { (JobSectorEnum.Private, false), 750000m},
           { (JobSectorEnum.QuasiGovernmental, false), 800000m},
           { (JobSectorEnum.Military, false), 3000000m },
};
    }
}
