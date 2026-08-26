using NAQDI.Core.Dto.Integraion.Email;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.Core.Notifications
{
    public interface IEmailNotification
    {
        Task<bool> SendMailAsync(SendEmailInput model);

    }
}
