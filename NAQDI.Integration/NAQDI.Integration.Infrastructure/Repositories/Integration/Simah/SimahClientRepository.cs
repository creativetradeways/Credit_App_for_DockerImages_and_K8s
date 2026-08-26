using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Entities.Integeration.Simah;
using CREDIT.Integration.Core.Repositories.Integration.Simah;
using CREDIT.Integration.Infrastructure.Data;
using CREDIT.Integration.Infrastructure.Helpers;
using CREDIT.Integration.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;


namespace CREDIT.Integration.Infrastructure.Repositories.Integration.Simah
{
    public class SimahClientRepository : Repository<SimahClient>, ISimahClientRepository
    {
        private readonly DbSet<SimahClient> _dbSet;
        private readonly AppSettingsConfiguration _appSettings;

        public SimahClientRepository(
            NAQDIIntegrationContext context,
            AppSettingsConfiguration appSettings)
            : base(context)
        {
            _dbSet = context.Set<SimahClient>();
            _appSettings = appSettings;
        }

        public async Task<SimahClient?> GetClientSimahReportByClientIdAsync(string clientId, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(clientId))
                return null;

            var item = await _dbSet.AsNoTracking()
                .Where(x => x.ClientId == clientId)
                .OrderByDescending(x => x.CreateDate)
                .FirstOrDefaultAsync(token);

            if (item != null)
                DecryptSimahClientData(item);

            return item;
        }

        public async Task<List<SimahClient>> GetAllClientSimahReportsByClientIdAsync(string clientId, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(clientId))
                return new List<SimahClient>();

            var items = await _dbSet.AsNoTracking()
                .Where(x => x.ClientId == clientId)
                .OrderByDescending(x => x.CreateDate)
                .ToListAsync(token);

            foreach (var item in items)
                DecryptSimahClientData(item);

            return items;
        }

        /// <summary>
        /// Decrypts all encrypted fields of a SimahClient entity using AES.
        /// </summary>
        private void DecryptSimahClientData(SimahClient item)
        {
            var key = _appSettings.Settings.SecurityManager;
            if (string.IsNullOrEmpty(key))
                throw new InvalidOperationException("SecurityManager key is not configured.");

            string Decrypt(string? value) => string.IsNullOrEmpty(value) ? value : AESEncryption.Decrypt(value, key);

            item.Score = Decrypt(item.Score);
            item.InsuranceOutstading = Decrypt(item.InsuranceOutstading);
            item.OtherFinancialOutstading = Decrypt(item.OtherFinancialOutstading);
            item.PersonalLoan = Decrypt(item.PersonalLoan);
            item.PersonalLoanOutstading = Decrypt(item.PersonalLoanOutstading);
            item.TotalOutstanding = Decrypt(item.TotalOutstanding);
            item.TotalLiablilites = Decrypt(item.TotalLiablilites);
            item.AutoleaseLoan = Decrypt(item.AutoleaseLoan);
            item.AutoleaseLoanOutstading = Decrypt(item.AutoleaseLoanOutstading);
            item.ChecksOutstading = Decrypt(item.ChecksOutstading);
            item.CreditCardLoan = Decrypt(item.CreditCardLoan);
            item.CreditCardLoanOutstading = Decrypt(item.CreditCardLoanOutstading);
            item.BuyNowPayLater = Decrypt(item.BuyNowPayLater);
            item.ServicesOutstading = Decrypt(item.ServicesOutstading);
            item.PropertyLoan = Decrypt(item.PropertyLoan);
            item.PropertyLoanOutstading = Decrypt(item.PropertyLoanOutstading);
            item.TelecomOutstading = Decrypt(item.TelecomOutstading);
        }
    }
}
