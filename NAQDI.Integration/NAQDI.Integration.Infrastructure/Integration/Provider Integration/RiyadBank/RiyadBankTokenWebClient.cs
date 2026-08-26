using CREDIT.Integration.Core.Dto.Integeration.RiyadBank.OutPut;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Inegration.ProvidersIntegration.RiyadBank;



namespace CREDIT.Integration.Infrastructure.Integration.Provider_Integration.RiyadBank
{
    public class RiyadBankTokenWebClient : IRiyadBankTokenWebClient
    {
        private readonly IRiyadBankTokenHttp _riyadBankTokenHttp;
        public RiyadBankTokenWebClient(
                    IRiyadBankTokenHttp riyadBankTokenHttp,
                    GlobalInfo globalInfo)
        {


            _riyadBankTokenHttp = riyadBankTokenHttp;

        }

        public async Task<RiyadBankTokenOutPut> GetTokenAsync(CancellationToken token)
        {
            var tokenRequest = new Dictionary<string, string>
                                    {
                                        { "grant_type", "client_credentials" },
                                        { "client_id", "your_client_id_here" },
                                        { "client_secret", "your_client_secret_here" }
                                    };

            RiyadBankTokenOutPut tokenResponse = await _riyadBankTokenHttp.GetRBTokenAsync(tokenRequest);

            return tokenResponse;

        }
    }
}


