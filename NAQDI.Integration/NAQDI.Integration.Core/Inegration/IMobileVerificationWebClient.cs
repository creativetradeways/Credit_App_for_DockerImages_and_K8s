using CREDIT.Integration.Core.Dto.Integeration.MobileVerification.InPut;
using CREDIT.Integration.Core.Dto.Integeration.MobileVerification.OutPut;

namespace CREDIT.Integration.Core.Inegration.Elm
{
    public interface IMobileVerificationWebClient
    {
        Task<MobileVerificationOutPutDTO> YakeenMobileVerification(MobileVerificationInPutDTO request, CancellationToken token);
    }
}
