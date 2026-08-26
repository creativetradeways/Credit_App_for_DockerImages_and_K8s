using CREDIT.Core.Dto.Integraion; 
using CREDIT.Core.Dto.Integraion.Wathq; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Inegration.Akar
{
    public interface IWatheqInegrationService
    {
        ServiceDto<WatheqResponseDto> CheckSaqStatus(WatheqRequestDto request, string UserId, string Channel , CancellationToken token);

    }
}
