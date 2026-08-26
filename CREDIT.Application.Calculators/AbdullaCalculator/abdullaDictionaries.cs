using CREDIT.Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Application.Calculators.AbdullaCalculator
{
    public class abdullaDictionaries
    {
        public static decimal CreditCardRatio = 0.05m;

        public static readonly Dictionary<JobSectorEnum, decimal> gosiDeductionRatio =
            new Dictionary<JobSectorEnum, decimal>
            {
                { JobSectorEnum.Military, 0.0925m},
                { JobSectorEnum.Government, 0.0925m},
                { JobSectorEnum.Private, 0.0975m},
                { JobSectorEnum.QuasiGovernmental, 0.0975m}
            };
    }
}
