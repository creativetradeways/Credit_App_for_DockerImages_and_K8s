using System.Threading.Tasks;
using CREDIT.Integration.Core.Entities.Logging;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.InPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.Yakeen;
using CREDIT.Integration.Application.Services.Yakeen;

namespace CREDIT.Integration.Application.Services.Interfaces
{
    public interface IYakeenService
    { 
        Task<BaseOutput<YakeenSaudiOrNonSauidiByNinOutPutDTO>> SaudiOrNonSaudiByNin(string Nin , string DOB , CancellationToken token);
        Task<BaseOutput<PersonNationalAddressInfoOutPutDTO>> SaudiOrNonSaudiAddressByNin(string Nin, string DOB, CancellationToken token);
        Task<YakeenClientDTO> GetYakeenClient(string Nin, CancellationToken token);
    }
}
