using MediatR;
using CREDIT.Auth.Core;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.FileServic.Commands.GetTempAttachmentPath
{
    public class GetTempAttachmentPathQueryHandler : IRequestHandler<GetTempAttachmentPathQuery,  string>
    {
        private readonly AuthAppSettingsConfiguration _settings;
        public GetTempAttachmentPathQueryHandler(AuthAppSettingsConfiguration settings)
        {
            _settings = settings;
        }

        public async Task< string> Handle(GetTempAttachmentPathQuery request, CancellationToken token)
        {
            var pathTemp = _settings.AttachmentSettings.TempAttachment;
            return pathTemp;
        }
    }
}

