using CREDIT.Integration.Core.Dto.Integeration.RiyadBank.OutPut;


namespace Credit.Integration.Application.Providers.Services.Interfaces
{
    public interface IRiyadBankTokenService
    {
        Task<RiyadBankTokenOutPut> GetTokenAsync(CancellationToken token);
    }
}
