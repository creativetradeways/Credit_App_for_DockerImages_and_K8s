using CREDIT.Integration.Core.Entities.Integeration.Lean;
using CREDIT.Integration.Core.Repositories.Base;

namespace CREDIT.Integration.Core.Repositories.Integration.Lean
{
	public interface ILeanIbanVerificationRepository : IRepository<LeanIbanVerification>
	{
		Task<LeanIbanVerification> GetByIbanAndNationalIdAsync(string iban, string nationalId, CancellationToken token);

	}
}
