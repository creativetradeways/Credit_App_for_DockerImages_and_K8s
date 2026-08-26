using MediatR;
using CREDIT.Auth.Core;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.FileServic.Commands.GetActualAttachmentPath
{
    public class GetActualAttachmentPathQueryHandler : IRequestHandler<GetActualAttachmentPathQuery, string>
    {
        private readonly AuthAppSettingsConfiguration _settings;
        public GetActualAttachmentPathQueryHandler(AuthAppSettingsConfiguration settings)
        {
            _settings = settings;
        }

        public async Task<string> Handle(GetActualAttachmentPathQuery request, CancellationToken token)
        {
            var pathActual = _settings.AttachmentSettings.ActualAttachment;
            return pathActual;
        }
    }
}

