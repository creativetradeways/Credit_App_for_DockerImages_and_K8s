using CREDIT.Integration.Core.Dto.Integeration.Simah.InPut;
using CREDIT.Integration.Core.Dto.Integeration.Simah.OutPut;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Inegration
{
    public interface ISimahWebClient
    {
        Task<HttpResponseMessage> SimahReport(SimahRequestInputDTO model, string language, CancellationToken t);
    }
}
