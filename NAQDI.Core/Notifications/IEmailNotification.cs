using CREDIT.Core.Dto.Integraion.Email;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT. Core.Notifications
{
    public interface IEmailNotification
    {
        [Post("/Send")]
        Task<ApiResponse<bool>> SendMailAsync(SendEmailInput model , CancellationToken token);

    }
}