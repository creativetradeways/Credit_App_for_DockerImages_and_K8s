using MediatR;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Global;
using CREDIT.Auth.Core.UnitOfWork; 
using CREDIT.Integration.Application.Services.Interfaces;
using System;
using System.IO;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks; 
 
namespace CREDIT.Auth.Application.Services.FileServic.Commands.UploadFile
{
    public class UploadFileCommandHandler : IRequestHandler<UploadFileCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly AuthAppSettingsConfiguration _settings;  
        private readonly IMediator _mediator;
        public UploadFileCommandHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo,
            AuthAppSettingsConfiguration settings, IMediator mediator )
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _settings = settings; 
            _mediator = mediator;
        }

        public async Task<string> Handle(UploadFileCommand request, CancellationToken token)
        {
            string pathToSave = GetTempAttachmentPath();
            if (!Directory.Exists(pathToSave))
                Directory.CreateDirectory(pathToSave);

            var fname = ContentDispositionHeaderValue.Parse(request.file.ContentDisposition).FileName.Trim('"');
            var prefix = fname.StartsWith("W", StringComparison.OrdinalIgnoreCase) ? "W" : "";
            var fnameSplit = fname.Split(".");
            var fNewName = prefix + Guid.NewGuid().ToString() + "." + fnameSplit[fnameSplit.Length - 1];
            var fullPath = Path.Combine(pathToSave, fNewName);

            if (request.file.Length > 0)
            {
                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    Serilog.Log.Information("OS: file Upload 'IF' part executed at :  " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt") + " with file length: " + request.file.Length);
                    await request.file.CopyToAsync(stream);
                }
            }
            else
            {
                Serilog.Log.Information("OS: file Upload 'ELSE' part executed at :  " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt") + " with file length: " + request.file.Length);
                throw new AppException(AuthExceptionEnum.InCorrectFileLength);
            }

            return fNewName;
        }
        public string GetTempAttachmentPath()
        {
            var pathTemp = _settings.AttachmentSettings.TempAttachment;
            return pathTemp;
        }
    }
}

