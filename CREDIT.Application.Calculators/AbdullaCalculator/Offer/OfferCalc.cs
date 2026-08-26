using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using Serilog;


namespace CREDIT.Application.Calculators.AbdullaCalculator.Offer
{
    public class OfferCalc
    {
        public OfferOutputDto CalculateMaxOffer(OfferInputDto offerInput, AbdullaCalcInputDto input)
        {          
            var output = new OfferOutputDto();

            output.MonthlyInstallment = offerInput.InstallmentFinalAvailableDecision;
            
            // Calculate ProductLimit with validation
            decimal denominator = ((offerInput.TenureInMonths / 12) * offerInput.FlatRateYearly + 1);
            if (denominator <= 0)
            {
                output.ProductLimit = 0m;
            }
            else
            {
                output.ProductLimit = (output.MonthlyInstallment * offerInput.TenureInMonths) / denominator;
            }
            
            output.GrossAmount = output.MonthlyInstallment * offerInput.TenureInMonths;
            output.ProcessingFees = output.ProductLimit * offerInput.FlatRateYearly;
            output.ProfitAmount = output.ProductLimit * offerInput.FlatRateYearly * (offerInput.TenureInMonths/12);
            output.FlatRate = input.FlatRateYearly;
            output.VATOfProcessingFees = output.ProcessingFees * offerInput.Vat;
         
            // Calculate DebtAmortizationRatioYearly with validation
            output.DebtAmortizationRatioYearly = CalculateDebtAmortizationRatio(
                offerInput.TenureInMonths, 
                output.MonthlyInstallment, 
                output.ProductLimit);
            
            return output;
        }

        private decimal CalculateDebtAmortizationRatio(int tenureInMonths, decimal monthlyInstallment, decimal productLimit)
        {
            // Validate inputs before calling Financial.Rate()
            if (tenureInMonths <= 0 || monthlyInstallment <= 0 || productLimit <= 0)
            {
                return 0m;
            }

            try
            {
                // Financial.Rate calculates the interest rate per period
                double rate = Financial.Rate(
                    tenureInMonths, 
                    (double)monthlyInstallment, 
                    (double)productLimit * -1);
                
                // Convert to annual rate and validate result
                double annualRate = rate * 12;
                
                // Validate the result is reasonable (between 0% and 100%)
                if (annualRate < 0 || annualRate > 1.0)
                {
                    return 0m;
                }
                
                return Convert.ToDecimal(annualRate);
            }
            catch (ArgumentException)
            {
                // Financial.Rate cannot converge with these values, return 0
                return 0m;
            }
        }
    }
}
