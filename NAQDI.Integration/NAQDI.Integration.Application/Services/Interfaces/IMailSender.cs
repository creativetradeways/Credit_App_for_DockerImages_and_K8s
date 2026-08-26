using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Integration.Application.Services.Interfaces
{
    public interface IMailSender
    {
        Task<bool> SendMailAsync(string to, string body, string subject , CancellationToken token);
    }
}
