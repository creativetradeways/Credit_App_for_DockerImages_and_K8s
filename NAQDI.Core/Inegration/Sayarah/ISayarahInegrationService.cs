using CREDIT.Core.Dto.Integraion;
using CREDIT.Core.Dto.Integraion.Sayarah;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace CREDIT.Core.Inegration.Sayarah
{
    public interface ISayarahInegrationService
    {
        ServiceDto<CarInformationResponseDto> GetCarInformationService(CarInformationRequestDto request, string ExternalId, string UserId, string Channel , CancellationToken token);
        ServiceDto<ReserveTheCarResponseDto >ReserveTheCarDuringTheClientSession(ReserveTheCarRequestDto input, string ExternalId, string UserId, string Channel , CancellationToken token);
        ServiceDto<AmountTransferResponseDto >AmountTransferNotification(AmountTransferRequestDto input, string ExternalId, string UserId, string Channel , CancellationToken token); 

    }
}
