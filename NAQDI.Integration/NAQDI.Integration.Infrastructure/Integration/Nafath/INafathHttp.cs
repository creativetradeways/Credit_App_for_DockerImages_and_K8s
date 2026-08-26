using CREDIT.Integration.Core.Dto.Integeration.Nafath;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Infrastructure.Integration.Nafath
{
    public interface INafathHttp
    {
        [Post("/request?local=ar&requestId={requestId}")]        
        Task<ApiResponse<string>> SendRequest([Body] SendNafathRequestModel request, string requestId, [Header("App-Id")] string appId, [Header("App-Key")] string appKey);

        [Post("/request/status")]
        Task<ApiResponse<string>> RequestStatus([Body] RetriveRequestStatusRequestModel request, [Header("App-Id")] string appId, [Header("App-Key")] string appKey);
    }
}
