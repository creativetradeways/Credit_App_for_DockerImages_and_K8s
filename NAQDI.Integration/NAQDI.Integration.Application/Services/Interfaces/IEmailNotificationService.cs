using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using CREDIT.Integration.Application.Services.Email;

namespace CREDIT.Integration.Application.Services.Interfaces
{
    public interface IEmailNotificationService
    {
        Task<bool> SendEmail(SendEmailInput model, CancellationToken token);
    }
}
