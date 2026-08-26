using CREDIT.Core.Entities.Attachment;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Providers
{
    public interface ICalculatorSettingsRepository : IRepository<CalculatorSettings>
    {
        Task<List<CalculatorSettings>> GetCalculaterSettingsByProviderId(long providerId, CancellationToken token);
        Task<bool> IsDuplicateCalculatorSettings(CalculatorSettings request,  CancellationToken token);
        Task<CalculatorSettings> GetCalculatorSettingsRecordByAllFactors(long providerId, long jobSectorId,decimal salary, long clientTypeId,long? militaryJobTitleId, CancellationToken token);
        Task<CalculatorSettings> GetCalculatorSettingsRecordById(long id, CancellationToken token);
    }
}
