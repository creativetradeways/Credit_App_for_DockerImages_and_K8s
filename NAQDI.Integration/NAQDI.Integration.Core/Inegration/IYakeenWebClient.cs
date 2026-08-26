using CREDIT.Integration.Core.Dto.Integeration.Yakeen;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.InPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Entities.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Inegration
{
    //integration with yakeen direct , log request and response in yakeen log 
    public interface IYakeenWebClient
    {
        YakeenClientInfoResponseModel GetYakeenClientData(CancellationToken token, YakeenInfoRequestModel request, ref YakeenIntegration log);
        //YakeenAddressResponseModel GetYakeenAddress(CancellationToken token, YakeenInfoRequestModel request, ref YakeenIntegration log);
   
        Task<YakeenSaudiOrNonSauidiByNinOutPutDTO> SaudiByNin(CancellationToken token, SaudiByNinRequestDTO model);
        Task<YakeenSaudiOrNonSauidiByNinOutPutDTO> NonSaudiByIqama(CancellationToken token, NonSaudiByNinRequestDTO model);
        Task<PersonNationalAddressInfoOutPutDTO> SaudiByAddressNin(CancellationToken token, SaudiByNinRequestDTO model);
        Task<PersonNationalAddressInfoOutPutDTO> NonSaudiAddressByNin(CancellationToken token, NonSaudiByNinRequestDTO model);

    }
}
