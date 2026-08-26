using MediatR;
using CREDIT.Core;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.PersonalLoan.Application.Services.FileServic.Commands.GetTempAttachmentPath
{
    public class GetTempAttachmentPathQueryHandler : IRequestHandler<GetTempAttachmentPathQuery,  string>
    {
        private readonly AppSettingsConfiguration _settings;
        public GetTempAttachmentPathQueryHandler(AppSettingsConfiguration settings)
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

