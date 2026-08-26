using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Core;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using MediatR;
using Microsoft.AspNetCore.StaticFiles;

namespace Credit.Dashboard.Application.Services.Requests.Queries.DownloadQuotationFile
{
    public class DownloadQuotationFileQueryHandler : IRequestHandler<DownloadQuotationFileQuery, Tuple<MemoryStream, string, string>>
    {
        private readonly AppSettingsConfiguration _settings;
        public DownloadQuotationFileQueryHandler(AppSettingsConfiguration settings)
        {
            _settings = settings;
        }
        public async Task<Tuple<MemoryStream, string, string>> Handle(DownloadQuotationFileQuery request, CancellationToken token)
        {
            var filePath = Path.Combine(GetActualAttachmentPath(), request.fileUrl);
            if (!File.Exists(filePath))
            {
                var tempFilePath = Path.Combine(GetTempAttachmentPath(), request.fileUrl);
                if (!File.Exists(tempFilePath))
                    throw new AppException(ExceptionEnum.RecordNotExist);

                filePath = tempFilePath;
            }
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

        public string GetTempAttachmentPath()
        {
            var pathTemp = _settings.AttachmentSettings.TempAttachment;

            return pathTemp;
        }
    }
}
