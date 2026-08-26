using MediatR;
using CREDIT.Auth.Application.Services.UseCases;
using CREDIT.Auth.Core;
using CREDIT.Auth.Core.Global; 
using CREDIT.Auth.Core.UnitOfWork;
using CREDIT.Integration.Application.Services.Interfaces;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
 

namespace CREDIT.Auth.Application.Services.FileServic.Commands.DeleteFileFromTempFolder
{
    public class DeleteFileFromTempFolderCommandHandler : IRequestHandler<DeleteFileFromTempFolderCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly AuthAppSettingsConfiguration _settings; 
        private readonly IMediator _mediator;
        public DeleteFileFromTempFolderCommandHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo,
            AuthAppSettingsConfiguration settings, IMediator mediator )
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _settings = settings; 
            _mediator = mediator; 
        }

        public async Task<bool> Handle(DeleteFileFromTempFolderCommand request, CancellationToken token)
        {
            string pathToRemove = GetTempAttachmentPath();
            if (Directory.Exists(pathToRemove))
            {
                var tempFilePath = Path.Combine(pathToRemove, request.fileName);
                if (File.Exists(tempFilePath))
                {
                    File.Delete(tempFilePath);
                }
            }
            return true;
        }

        public string GetTempAttachmentPath()
        {
            var pathTemp = _settings.AttachmentSettings.TempAttachment;
            return pathTemp;
        }
    }
}

