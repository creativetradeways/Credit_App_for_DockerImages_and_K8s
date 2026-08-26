using CREDIT.Auth.Core.Dto.SMS;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Helpers
{
    public interface IAuthSmsNotification
    {
        [Post("/Send")]
        Task<ApiResponse<bool>> SendSmsAsync(AuthSMSRequestDTO model, CancellationToken token);
    }
}