using MediatR;
using CREDIT.Auth.Core;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Auth.Application.Services.FileServic.Commands.GetFile
{
    public class GetFileQueryHandler : IRequestHandler<GetFileQuery, byte[]>
    {
        private readonly AuthAppSettingsConfiguration _settings;
        public GetFileQueryHandler(AuthAppSettingsConfiguration settings)
        {
            _settings = settings;
        }

        public async Task<byte[]> Handle(GetFileQuery request, CancellationToken token)
        {
            byte[] fileData = null;
            fileData = File.ReadAllBytes(request.filePath);
            return fileData;
        }
    }
}

