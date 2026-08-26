using CREDIT.Auth.Core.Dto.Authentication.OutPut;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core
{
    public interface ITokenHondler
    {
        Task<IdentityOutputBase<T>> GetToken<T>(string userId, string deviceId) where T : EndLoginOutput, new();

	}
}
