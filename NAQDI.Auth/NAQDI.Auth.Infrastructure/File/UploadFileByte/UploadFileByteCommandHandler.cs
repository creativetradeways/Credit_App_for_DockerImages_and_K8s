using MediatR;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Global;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks; 

namespace CREDIT.Auth.Infrastructure.File.UploadFileByte
{
    public class UploadFileByteCommandHandler : IRequestHandler<UploadFileByteCommand, string>
    {
        private readonly AuthAppSettingsConfiguration _settings;
        public UploadFileByteCommandHandler(AuthAppSettingsConfiguration settings)
        {
            _settings = settings;
        }

        public async Task<string> Handle(UploadFileByteCommand request, CancellationToken token)
        {
            string pathToSave = GetActualAttachmentPath();
            if (!Directory.Exists(pathToSave))
                Directory.CreateDirectory(pathToSave);

            var fnameSplit = request.filename.Split(".");
            var fNewName = Guid.NewGuid().ToString() + "." + fnameSplit[fnameSplit.Length - 1];
            var fullPath = Path.Combine(pathToSave, fNewName);

            if (request.file.Length > 0)
            {
                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    stream.Write(request.file, 0, request.file.Length);
                }
            }
            else
                throw new AppException(AuthExceptionEnum.InCorrectFileLength);
            return fNewName;
        }

        public string GetActualAttachmentPath()
        {
            var pathActual = _settings.AttachmentSettings.ActualAttachment; ;

            return pathActual;
        }
    }
}

