using MediatR;
using CREDIT.Core;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.PersonalLoan.Application.Services.FileServic.Commands.GetActualAttachmentPath
{
    public class GetActualAttachmentPathQueryHandler : IRequestHandler<GetActualAttachmentPathQuery, string>
    {
        private readonly AppSettingsConfiguration _settings;
        public GetActualAttachmentPathQueryHandler(AppSettingsConfiguration settings)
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

