using CREDIT.Application.Calculators.AbdullaCalculator;
using CREDIT.Application.Calculators.SahlCalculator;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Providers;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using CREDIT.Integration.Core.Entities.Integeration.Simah;

namespace CREDIT.Application.Calculators
{
    public class ProvidersCalc
    {
        public static FundingResponseDto DashboardProviderSelectionForFunding(
            InquiryRequest inquiry, 
            Provider provider,
            SimahClient simahData, 
            FundingResponseDto result, 
            DakhleeResponseModel dakhleResult,
            decimal flatRate)
        {
            //if (provider.Key == "dashboard1" || provider.Key == "dashboard2" || provider.Key == "dashboard3")
            //{
            //    result = SahlCalcHelper.CallSahlCalculatorForFunding(inquiry, provider, simahData, dakhleResult);
            //}
            //else if (provider.Key == "Abdullah")
            //{
                result = AbdullaCalcHelper.CallAbdullahCalcForFunding(inquiry, dakhleResult, simahData, flatRate);
            //}

            return result;
        }

        public static InitialFundingResponseDto DashboardProviderSelectionForInitialFunding(
            InquiryRequest inquiry, 
            Provider provider, 
            InitialFundingResponseDto result,
            decimal flatRate)
        {
            //if (provider.Key == "dashboard1" || provider.Key == "dashboard2" || provider.Key == "dashboard3")
            //{
            //    result = SahlCalcHelper.CallSahlCalculatorForInitialFunding(inquiry, provider);
            //}
            //else if (provider.Key == "Abdullah")
            //{
                result = AbdullaCalcHelper.CallAbdullahCalculatorForInitialFunding(inquiry, flatRate);
            //}

            return result;
        }
    }
}
