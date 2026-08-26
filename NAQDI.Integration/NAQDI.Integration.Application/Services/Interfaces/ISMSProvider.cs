using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using CREDIT.Integration.Core.UnitOfWork;
using CREDIT.Integration.Infrastructure.Data;
using CREDIT.Integration.Application.Services.SMS;

namespace CREDIT.Integration.Application.Services.Interfaces
{
    public interface ISMSProvider
    {
        Task<SMSResponseDTO> SendSms(SMSRequestDTO model, CancellationToken token);
    }
}
