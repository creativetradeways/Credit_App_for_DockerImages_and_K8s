using CREDIT.Core.Dto.Integraion.Email;
using CREDIT.Core.Dto.Integraion.SMS;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT. Core.Notifications
{
    public interface ISmsNotification
    {
        [Post("/Send")]
        Task<ApiResponse<bool>> SendSmsAsync(SmsRequestDto model, CancellationToken token);

    }
}