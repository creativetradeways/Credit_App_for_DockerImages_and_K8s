using CREDIT.Core;
using CREDIT.Core.Dto.Integraion.Attachment;
using CREDIT.Core.Entities.Attachment;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AttachmentToUploadByClient = CREDIT.Core.Dto.Integraion.Attachment.AttachmentToUploadByClient;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;
using System.Threading;

using IEmailNotification = CREDIT.Core.Notifications.IEmailNotification;
using MediatR;
using System.IO;
using System.Net.Http.Headers;
using CREDIT.Integration.Application.Services.Interfaces;

namespace CREDIT.PropertyLoan.Application.Services.FileServic.Commands.UploadFile
{
    public class UploadFileCommandHandler : IRequestHandler<UploadFileCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;
        private readonly IEmailNotification _mailSender;
        private readonly IMailCreator _mailCreator;
        private readonly IFundingProviderFactory _fundingProviderFactory;
        private readonly IMediator _mediator;
        public UploadFileCommandHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo,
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

        public async Task<string> Handle(UploadFileCommand request, CancellationToken token)
        {
            string pathToSave = GetTempAttachmentPath();
            if (!Directory.Exists(pathToSave))
                Directory.CreateDirectory(pathToSave);            

            var fname = ContentDispositionHeaderValue.Parse(request.file.ContentDisposition).FileName.Trim('"');
            var fnameSplit = fname.Split(".");
            var fNewName = Guid.NewGuid().ToString() + "." + fnameSplit[fnameSplit.Length - 1];
            var fullPath = Path.Combine(pathToSave, fNewName);
             
            if (request.file.Length > 0)
            {
                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    request.file.CopyToAsync(stream);
                }
            }
            else
                throw new AppException(ExceptionEnum.InCorrectFileLength);
            return fNewName;
        }
        public string GetTempAttachmentPath()
        {
            var pathTemp = _settings.AttachmentSettings.TempAttachment;
            return pathTemp;
        }
    }
}

