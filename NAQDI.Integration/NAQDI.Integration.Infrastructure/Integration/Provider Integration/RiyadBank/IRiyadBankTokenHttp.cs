using CREDIT.Integration.Core.Dto.Integeration.RiyadBank.OutPut;
using Microsoft.AspNetCore.Authentication.OAuth;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Infrastructure.Integration.Provider_Integration.RiyadBank
{
    public interface IRiyadBankTokenHttp
    {
        [Post("/oauth2/token")]
        [Headers("Content-Type: application/x-www-form-urlencoded")]
        Task<RiyadBankTokenOutPut> GetRBTokenAsync([Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> request);
    }
}
