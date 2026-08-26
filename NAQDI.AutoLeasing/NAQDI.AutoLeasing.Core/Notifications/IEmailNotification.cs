using NAQDI.AutoLeasing.Core.Dto.Integraion.Email;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Notifications
{
    public interface IEmailNotification
    {
        Task<bool> SendMailAsync(SendEmailInput model);

    }
}
