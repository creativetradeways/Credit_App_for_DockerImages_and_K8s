using NAQDI.Core.Dto.Integraion;
using NAQDI.Core.Dto.Integraion.Akar;
using NAQDI.Core.Entities.Aqar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.Core.Inegration.Aqar
{
    public interface IAqarInegrationService
    {
        ServiceDto<AqarInfoResponseDTO> GetAqarInformationService(AqarRequestDTO request,AqarProvider provider,  string ExternalId, string UserId, string Channel);
    }
}
