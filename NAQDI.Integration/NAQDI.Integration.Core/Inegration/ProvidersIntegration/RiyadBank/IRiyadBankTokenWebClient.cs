using CREDIT.Integration.Core.Dto.Integeration.RiyadBank.OutPut;
namespace CREDIT.Integration.Core.Inegration.ProvidersIntegration.RiyadBank
{
    public interface IRiyadBankTokenWebClient
    {
       
            Task<RiyadBankTokenOutPut> GetTokenAsync(CancellationToken token);
        

    }
}
