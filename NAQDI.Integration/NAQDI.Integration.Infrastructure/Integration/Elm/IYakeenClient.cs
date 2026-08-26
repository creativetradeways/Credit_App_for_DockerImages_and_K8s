using CREDIT.Core.Dto.Integraion.Yakeen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Infrastructure.Integration.Elm
{
    public interface IYakeenClient
    {
        Task<YakeenBaseOutput<bool>> YakeenIBANVerificationAsync(CancellationToken token, string NationalId, string Iban, string channel, string lang);
        Task<List<IbanInfo>> GetInsuredIbanList(CancellationToken token, string nationalId, string lang);
    }
}
