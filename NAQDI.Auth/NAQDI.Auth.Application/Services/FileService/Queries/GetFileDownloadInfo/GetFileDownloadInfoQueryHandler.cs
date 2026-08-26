using MediatR;
using Microsoft.AspNetCore.StaticFiles;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Global;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks; 

namespace CREDIT.Auth.Application.Services.FileServic.Commands.GetFileDownloadInfo
{
    public class GetFileDownloadInfoQueryHandler : IRequestHandler<GetFileDownloadInfoQuery, Tuple<MemoryStream, string, string>>
    {
        private readonly AuthAppSettingsConfiguration _settings;
        public GetFileDownloadInfoQueryHandler(AuthAppSettingsConfiguration settings)
        {
            _settings = settings;
        }
        public async Task<Tuple<MemoryStream, string, string>> Handle(GetFileDownloadInfoQuery request, CancellationToken token)
        {
            var filePath = Path.Combine(GetActualAttachmentPath(), request.fileUrl);
            if (!System.IO.File.Exists(filePath)) throw new AppException(AuthExceptionEnum.RecordNotExist);
            var memory = new MemoryStream(); await using (var stream = new FileStream(filePath, FileMode.Open))
            { await stream.CopyToAsync(memory); }
            memory.Position = 0; return new Tuple<MemoryStream, string, string>(memory, GetContentType(filePath), filePath);
        }
        private string GetContentType(string path)
        {
            var provider = new FileExtensionContentTypeProvider();
            string contentType;
            if (!provider.TryGetContentType(path, out contentType))
            { contentType = "application/octet-stream"; }
            return contentType;
        }
        public string GetActualAttachmentPath()
        {
            var pathActual = _settings.AttachmentSettings.ActualAttachment;

            return pathActual;
        }

    }
}

