using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Entities.Integeration.Lean;
using CREDIT.Integration.Core.Repositories.Integration.Lean;
using CREDIT.Integration.Infrastructure.Data;
using CREDIT.Integration.Infrastructure.Helpers;
using CREDIT.Integration.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1.Ocsp;

namespace CREDIT.Integration.Infrastructure.Repositories.Integration.Lean
{
	public class LeanIbanVerificationRepository : Repository<LeanIbanVerification>, ILeanIbanVerificationRepository
	{
		private readonly DbSet<LeanIbanVerification> _ibanVerification;
        private readonly AppSettingsConfiguration _settings;
        public LeanIbanVerificationRepository(NAQDIIntegrationContext _context, AppSettingsConfiguration settings) : base(_context) 
		{
			_ibanVerification = context.Set<LeanIbanVerification>();
			_settings = settings;
        }

		public async Task<LeanIbanVerification?> GetByIbanAndNationalIdAsync(string iban, string nationalId, CancellationToken token)
		{

            var ibanVerification= await _ibanVerification.FirstOrDefaultAsync(
                 x => x.Iban == iban &&
                      x.IdentificationNumber == nationalId,
            token
        );

            if (ibanVerification is not null)
            {
                ibanVerification.Iban               = AESEncryption.Decrypt(ibanVerification.Iban, _settings.Settings.SecurityManager);
                ibanVerification.AccountHolderName  = AESEncryption.Decrypt(ibanVerification.AccountHolderName, _settings.Settings.SecurityManager);
                ibanVerification.SwiftCode          = AESEncryption.Decrypt(ibanVerification.SwiftCode, _settings.Settings.SecurityManager);
                ibanVerification.BankNameEn         = AESEncryption.Decrypt(ibanVerification.BankNameEn, _settings.Settings.SecurityManager);
                ibanVerification.BankNameAr         = AESEncryption.Decrypt(ibanVerification.BankNameAr, _settings.Settings.SecurityManager);
            }
			return ibanVerification;
        }
	}
}
