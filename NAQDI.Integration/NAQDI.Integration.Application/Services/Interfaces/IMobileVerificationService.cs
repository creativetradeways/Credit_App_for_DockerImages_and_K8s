using System.Threading.Tasks;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.MobileVerification.InPut;
using CREDIT.Integration.Core.Dto.Integeration.MobileVerification.OutPut;

namespace CREDIT.Integration.Application.Services.Interfaces
{
    public interface IMobileVerificationService
    {
        Task<BaseOutput<MobileVerificationOutPutDTO>> VerifyMobileNumber(MobileVerificationInPutDTO model, CancellationToken token);

    }
}
