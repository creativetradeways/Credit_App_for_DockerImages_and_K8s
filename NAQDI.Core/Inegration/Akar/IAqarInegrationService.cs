using CREDIT.Core.Dto.Integraion;
using CREDIT.Core.Dto.Integraion.Akar;
using CREDIT.Core.Entities.Property;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Inegration.Akar
{
    public interface IAqarInegrationService
    { 
       ServiceDto<AqarInfoResponseDTO> GetAqarInformationService(AqarRequestDTO request,AqarProvider provider,  string ExternalId, string UserId, string Channel, CancellationToken token);
    }
}
