using CREDIT.Core;
using CREDIT.Core.Global;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Infrastructure.Notifications
{
    public class IntegrationHeaderHandler : DelegatingHandler
    {
        private readonly AppSettingsConfiguration _settings;

        public IntegrationHeaderHandler(AppSettingsConfiguration settings)
        {
            _settings = settings;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            request.Headers.Add("lang", GlobalInfo.Lang);
            request.Headers.Add(_settings.SystemUrl.IntegrationApiKeyName, _settings.SystemUrl.IntegrationApiKeyValue);
            
            return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
    }
}
