using Microsoft.EntityFrameworkCore;
using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Repositories.Integration.Dakhlee;
using CREDIT.Integration.Infrastructure.Data;
using CREDIT.Integration.Infrastructure.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Infrastructure.Helpers;

namespace CREDIT.Integration.Infrastructure.Repositories.Integration.Dakhlee
{
    public class DakhleeClientRepository : Repository<DakhleeClient>, IDakhleeClientRepository
    {
        private readonly DbSet<DakhleeClient> dbSet;
        private readonly GlobalInfo globalInfo;
        private readonly AppSettingsConfiguration appSettings;

        public DakhleeClientRepository(
            NAQDIIntegrationContext _econtext,
            GlobalInfo globalInfo,
            AppSettingsConfiguration appSettings
        ) : base(_econtext)
        {
            dbSet = context.Set<DakhleeClient>();
            this.globalInfo = globalInfo;
            this.appSettings = appSettings;
        }

        private void DecryptClientData(DakhleeClient client)
        {
            if (client == null) return;

            string DecryptOrDefault(string value) => value != "0" ? AesEncryption.Decrypt(value, appSettings.Settings.SecurityManager) : "0";

            client.BasicWage = DecryptOrDefault(client.BasicWage);
            client.HousingAllowance = DecryptOrDefault(client.HousingAllowance);
            client.OtherAllowance = DecryptOrDefault(client.OtherAllowance);
            client.AgencyCode = AesEncryption.Decrypt(client.AgencyCode, appSettings.Settings.SecurityManager);
            client.AgencyName = AesEncryption.Decrypt(client.AgencyName, appSettings.Settings.SecurityManager);
            client.AccountNumber = AesEncryption.Decrypt(client.AccountNumber, appSettings.Settings.SecurityManager);
            client.BankCode = AesEncryption.Decrypt(client.BankCode, appSettings.Settings.SecurityManager);
            client.BankName = AesEncryption.Decrypt(client.BankName, appSettings.Settings.SecurityManager);
            client.EmployeeJobNumber = AesEncryption.Decrypt(client.EmployeeJobNumber, appSettings.Settings.SecurityManager);
            client.EmployeeJobTitle = AesEncryption.Decrypt(client.EmployeeJobTitle, appSettings.Settings.SecurityManager);
            client.PayMonth = DecryptOrDefault(client.PayMonth);
            client.BasicSalary = DecryptOrDefault(client.BasicSalary);
            client.TotalAllownces = DecryptOrDefault(client.TotalAllownces);
            client.TotalDeductions = DecryptOrDefault(client.TotalDeductions);
            client.NetSalary = DecryptOrDefault(client.NetSalary);
            client.AgencyEmploymentDate = AesEncryption.Decrypt(client.AgencyEmploymentDate, appSettings.Settings.SecurityManager);
        }

        public async Task<DakhleeClient> GetDakhleeClient(string clientId, CancellationToken token)
        {
            var item = await context.DakhleeClients.AsNoTracking()
                .Where(x => x.ClientId == clientId &&
                            x.CreateDate.AddDays(appSettings.DakhleeSettings.DakhleeDataNumberOfDaysToInvalidate) > DateTime.Now)
                .OrderByDescending(x => x.CreateDate)
                .FirstOrDefaultAsync(token);

            DecryptClientData(item);

            return item;
        }

        public async Task<List<DakhleeClient>> GetAllDakhleeData(string clientId, CancellationToken token)
        {
            var items = await context.DakhleeClients.AsNoTracking()
                .Where(x => x.ClientId == clientId)
                .OrderByDescending(x => x.CreateDate)
                .ToListAsync(token);

            foreach (var item in items)
            {
                DecryptClientData(item);
            }

            return items;
        }
    }
}
