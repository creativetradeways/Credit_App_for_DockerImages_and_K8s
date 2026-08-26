using MediatR;
using CREDIT.Core;
using CREDIT.Core.Global;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;

namespace CREDIT.PersonalLoan.Application.Services.FileServic.Commands.UploadFiles
{
    public class UploadFilesCommandHandler : IRequestHandler<UploadFilesCommand, List<string>>
    {
        private readonly AppSettingsConfiguration _settings;
        public UploadFilesCommandHandler(AppSettingsConfiguration settings)
        {
            _settings = settings;
        }

        public async Task<List<string>> Handle(UploadFilesCommand request, CancellationToken token)
        {
            string pathToSave = GetTempAttachmentPath();
            if (!Directory.Exists(pathToSave))
                Directory.CreateDirectory(pathToSave);

            var fileNames = new List<string>();
            foreach (var formFile in request.files)
            {
                var fname = ContentDispositionHeaderValue.Parse(formFile.ContentDisposition).FileName.Trim('"');
                var fnameSplit = fname.Split(".");
                var fNewName = Guid.NewGuid().ToString() + "." + fnameSplit[fnameSplit.Length - 1];
                var fullPath = Path.Combine(pathToSave, fNewName);
                fileNames.Add(fNewName);
                if (formFile.Length > 0)
                {
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        formFile.CopyToAsync(stream);
                    }
                }
                else
                    throw new AppException(ExceptionEnum.InCorrectFileLength);

            }
            return fileNames;
        }
        public string GetTempAttachmentPath()
        {
            var pathTemp = _settings.AttachmentSettings.TempAttachment;

            return pathTemp;
        }
    }
}

