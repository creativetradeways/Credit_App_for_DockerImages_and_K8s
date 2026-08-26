using NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Sayarah.Input;
using NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Sayarah.Output;
using NAQDI.AutoLeasing.Core.Dto.Integraion;
using NAQDI.AutoLeasing.Core.Dto.Integraion.Sayarah;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Inegration.Sayarah
{
    public interface ISayarahInegrationService
    {
        ServiceDto<CarInformationResponseDto> GetCarInformationService(CarInformationRequestDto request, string ExternalId, string UserId, string Channel);
        ServiceDto<ReserveTheCarResponseDto >ReserveTheCarDuringTheClientSession(ReserveTheCarRequestDto input, string ExternalId, string UserId, string Channel);
        ServiceDto<AmountTransferResponseDto >AmountTransferNotification(AmountTransferRequestDto input, string ExternalId, string UserId, string Channel); 

    }
}
