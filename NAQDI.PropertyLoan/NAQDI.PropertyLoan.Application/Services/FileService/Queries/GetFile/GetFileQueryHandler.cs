using MediatR;
using CREDIT.Core;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.PropertyLoan.Application.Services.FileService.Commands.GetFile
{
    public class GetFileQueryHandler : IRequestHandler<GetFileQuery, byte[]>
    {
        private readonly AppSettingsConfiguration _settings;
        public GetFileQueryHandler(AppSettingsConfiguration settings)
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

