using NAQDI.Core.Dto.Integraion; 
using NAQDI.Core.Dto.Integraion.Wathq;
using NAQDI.Core.Entities.Aqar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.Core.Inegration.Wathq
{
    public interface IWatheqInegrationService
    {
        ServiceDto<WatheqResponseDto> CheckSaqStatus(WatheqRequestDto request, string UserId, string Channel);

    }
}
