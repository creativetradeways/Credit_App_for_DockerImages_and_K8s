using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Application.Calculators.AbdullaCalculator.Offer
{
    public class OfferInputDto
    {
        public int TenureInMonths { get; set; }
        public decimal FlatRateYearly { get; set; }
        public decimal InstallmentFinalAvailableDecision { get; internal set; }
        public decimal Vat { get; internal set; }

    }
}
