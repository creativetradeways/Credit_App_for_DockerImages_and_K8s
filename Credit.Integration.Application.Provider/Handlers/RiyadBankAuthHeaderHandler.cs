using Credit.Integration.Application.Providers.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Credit.Integration.Application.Providers.Handlers
{ 
public class RiyadBankAuthHeaderHandler : DelegatingHandler
{
    private readonly IRiyadBankTokenService _tokenService;

    public RiyadBankAuthHeaderHandler(IRiyadBankTokenService tokenService)
    {
        _tokenService = tokenService;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = await _tokenService.GetTokenAsync(cancellationToken);

       // if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
}