using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Application.Calculators.AbdullaCalculator.Offer
{
    public class OfferOutputDto
    {
        public decimal ProductLimit { get; set; }
        public decimal GrossAmount { get; set; }
        public decimal ProcessingFees { get; set; }
        public decimal DebtAmortizationRatioYearly { get; set; }
        public decimal ProfitAmount { get; set; }
        public decimal MonthlyInstallment { get; set; }
        public decimal VATOfProcessingFees { get; set; }
        public decimal FlatRate { get; internal set; }
    }
}
