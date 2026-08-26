using MediatR;
using CREDIT.Core;
using CREDIT.Core.Global;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.UnitOfWork;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using IEmailNotification = CREDIT.Core.Notifications.IEmailNotification;
using CREDIT.Integration.Application.Services.Interfaces;


namespace CREDIT.PersonalLoan.Application.Services.FileServic.Commands.DeleteFileFromTempFolder
{
    public class DeleteFileFromTempFolderCommandHandler : IRequestHandler<DeleteFileFromTempFolderCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;
        private readonly IEmailNotification _mailSender;
        private readonly IMailCreator _mailCreator;
        private readonly IFundingProviderFactory _fundingProviderFactory;
        private readonly IMediator _mediator;
        public DeleteFileFromTempFolderCommandHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo,
            AppSettingsConfiguration settings, IEmailNotification mailSender,
            IMailCreator mailCreator, IMediator mediator,
             IFundingProviderFactory fundingProviderFactory)
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _settings = settings;
            _mailSender = mailSender;
            _mailCreator = mailCreator;
            _mediator = mediator;
            _fundingProviderFactory = fundingProviderFactory;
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

