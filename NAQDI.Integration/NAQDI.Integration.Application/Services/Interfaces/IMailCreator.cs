using CREDIT.Core.Enum;
using CREDIT.Integration.Application.Services.Email;
using CREDIT.Integration.Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Integration.Application.Services.Interfaces
{
    public interface IMailCreator
    {
        Task<string> CreateMailSubject(CancellationToken t, EN_MailMethodsEnum method);
        Task<string> CreateMailBody(CancellationToken t, SendEmailInput model );
        Task<string> CreateMailBody(CancellationToken t, string lang, string userId, string clientId, string UserName,
        
            EN_MailMethodsEnum method, int ProductType, string key = "");
    }
}

