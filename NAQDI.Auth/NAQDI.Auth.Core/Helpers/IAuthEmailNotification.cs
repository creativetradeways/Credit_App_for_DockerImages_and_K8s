using CREDIT.Auth.Core.Dto.Email.Input;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Core.Helpers
{
    public interface IAuthEmailNotification
    {
        [Post("/Send")]
        Task<ApiResponse<bool>> SendMailAsync([Body] AuthSendEmailInputDto model, CancellationToken token);

    }
}