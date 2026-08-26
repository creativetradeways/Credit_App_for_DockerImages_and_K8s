using MediatR;
using CREDIT.AutoLeasing.Application.Services.FileServic.Commands.CopyFileToActualFolder;
using CREDIT.AutoLeasing.Application.Services.FileServic.Commands.DeleteFileFromTempFolder;
using CREDIT.AutoLeasing.Application.Services.FileServic.Commands.GetActualAttachmentPath;
using CREDIT.AutoLeasing.Application.Services.FileServic.Commands.GetTempAttachmentPath;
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
using System.Threading;
using System.Threading.Tasks;
using AttachmentToUploadByClient = CREDIT.Core.Dto.Integraion.Attachment.AttachmentToUploadByClient;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;
using IEmailNotification = CREDIT.Core.Notifications.IEmailNotification;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Application.DTO.Dto.Attachment.Output;


namespace CREDIT.AutoLeasing.Application.Services.AttachmentNotificationRequestC.Commands.UploadAttachment
{
    public class UploadAttachmentCommandHandler : IRequestHandler<UploadAttachmentCommand, UploadAttachmentOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;
        private readonly IEmailNotification _mailSender;
        private readonly IMailCreator _mailCreator;
        private readonly IFundingProviderFactory _fundingProviderFactory; 
        private readonly IMediator _mediator;
        public UploadAttachmentCommandHandler(IUnitOfWork unitOfWork, GlobalInfo globalInfo,
            AppSettingsConfiguration settings, IEmailNotification mailSender,
            IMailCreator mailCreator, IMediator mediator,
             IFundingProviderFactory fundingProviderFactory )
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;
            _settings = settings;
            _mailSender = mailSender;
            _mailCreator = mailCreator;
            _mediator = mediator;
            _fundingProviderFactory = fundingProviderFactory; 
        }

        public async Task<UploadAttachmentOutputDto> Handle(UploadAttachmentCommand request, CancellationToken token)
        {
            var output = new UploadAttachmentOutputDto();
            var notification = await _unitOfWork.AttachmentNotificationRequest.GetByIdAsync(request.input[0].AttachmentNotificationRequestId, token);
            if (notification == null)
            {
                throw new AppException(ExceptionEnum.ItemNotFound);
            }

            var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(notification.ReferenceId, request.ProductTypeId, token);
            if (fundingResponse == null)
            {
                throw new AppException(ExceptionEnum.ItemNotFound);
            }

            var provider = await _unitOfWork.Provider.GetById(fundingResponse.ProviderId, token);
            if (provider == null)
            {
                throw new AppException(ExceptionEnum.ProviderNotFound);
            }
            var fundingProvider = _fundingProviderFactory.Create(provider);
            if (fundingProvider == null)
            {
                throw new AppException(ExceptionEnum.ProviderNotFound);
            }

            var requestModel = new SubmitAttachmentsRequestDto();
            requestModel.ReferenceId = fundingResponse.ReferenceId;
            requestModel.AttachmentToUploadByClient = new List<AttachmentToUploadByClient>();
            foreach (var item in request.input)
            {
                requestModel.AttachmentToUploadByClient.Add(new AttachmentToUploadByClient
                {
                    AttachmentCode = item.AttachmentCode,
                    AttachmentFormatCode = GetFormatCode(item.FileName),
                    AttachmentFileUrl = _settings.SystemUrl.DownloadFile + item.FileName
                });
            }
            var result = fundingProvider.SubmitAttachments(requestModel, fundingResponse.CreateUser, GlobalInfo.Channel, fundingResponse.ExternalId, ProductTypeEnum.AutoLeasing, token);
            if (result == null || result.StatusCode != StatusCodeEnum.Success)
            {
                throw new AppException(ExceptionEnum.FailedToSubmitAttachmnet);
            }

            foreach (var item in request.input)
            {
                string temppath = await _mediator.Send(new GetTempAttachmentPathQuery(), token);
                string actualpath = await _mediator.Send(new GetActualAttachmentPathQuery(), token);
                var res = await _mediator.Send(new CopyFileToActualFolderCommand(item.FileName, temppath, actualpath), token);
                if (res)
                {
                    await _mediator.Send(new DeleteFileFromTempFolderCommand(item.FileName), token);
                }
                else
                {
                    throw new AppException(ExceptionEnum.FailedToSubmitAttachmnet);
                }
            }
            var listOfUpload = Mapper.MapperObject.Mapper.Map<List<UserUploadedAttachment>>(request
                .input);
            listOfUpload = listOfUpload.Select(x =>
            {
                x.CreateDate = DateTime.Now;
                x.CreateUser = _globalInfo.UserId;
                x.ReferenceId = notification.ReferenceId;
                x.CreateUserName = _globalInfo.UserName;
                return x;
            }).ToList();

            _unitOfWork.UserUploadedAttachment.AddRangeAsync(listOfUpload, token);
            _unitOfWork.CompleteAsync(token);
            output.Submitted = true;
            return output;
        }


        private int GetFormatCode(string name)
        {
            var extention = name.Split(".")[1];
            switch (extention)
            {
                case "pdf":
                    return (int)FormatType.PDF;
                case "jpg":
                case "jpeg":
                case "png":
                    return (int)FormatType.Image;
                case "xlsx":
                    return (int)FormatType.Excel;
                default: return 0;
            }
        }

    }
}

   