using MediatR;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen;
using CREDIT.CreditCard.Application.Services.UseCases;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.Application.Services.FileServic.Commands.DeleteFileFromTempFolder;
using CREDIT.CreditCard.Application.Services.FileServic.Commands.GetTempAttachmentPath;
using CREDIT.CreditCard.Application.Services.FileServic.Commands.GetActualAttachmentPath;
using CREDIT.CreditCard.Application.Services.FileServic.Commands.CopyFileToActualFolder;
using CREDIT.Application.DTO.Dto.Attachment.Output;

namespace CREDIT.CreditCard.Application.Services.Funding.Commands.UploadFundingFiles
{
    public class UploadFundingFilesCommandHandler : IRequestHandler<UploadFundingFilesCommand, UploadAttachmentOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork; 
        private readonly GlobalInfo _globalInfo; 
        private readonly IMediator _mediator;

        public UploadFundingFilesCommandHandler(
            IUnitOfWork unitOfWork, 
            GlobalInfo globalInfo,
            IMediator mediator)
        {
            _unitOfWork = unitOfWork; 
            _globalInfo = globalInfo;
            _mediator = mediator;
            
        }
        public async Task<UploadAttachmentOutputDto> Handle(UploadFundingFilesCommand request, CancellationToken token)
        {
            var output = new UploadAttachmentOutputDto();
            var requestedAttachmentsByProvider = await _unitOfWork.RequestedProviderAttachment.GetAllRequestedFiles(request.input[0].ProviderId, request.input[0]?.ExternalId, token);
            if (requestedAttachmentsByProvider == null)
                throw new AppException(ExceptionEnum.NoProviderRequestedFilesExisted);
            foreach (var item in request.input)
            {
                if (requestedAttachmentsByProvider.First(x => x.AttachmentCode == item.AttachmentCode) == null)
                {
                    throw new AppException(ExceptionEnum.NoProviderRequestedFilesExisted);
                }
            }
            foreach (var item in requestedAttachmentsByProvider)
            {
                var filename = request.input.First(x => x.AttachmentCode == item.AttachmentCode).FileName;
                string temppath = await _mediator.Send(new GetTempAttachmentPathQuery(), token);
                string actualpath = await _mediator.Send(new GetActualAttachmentPathQuery(), token);
                var res = await _mediator.Send(new CopyFileToActualFolderCommand(filename, temppath, actualpath), token);
                if (res)
                {
                    await  _mediator.Send(new DeleteFileFromTempFolderCommand(filename),token);
                    await _unitOfWork.RequestedProviderAttachment.SetRequestedFileIsUploaded((int)item.Id, token);
                    await _unitOfWork.CompleteAsync(token);
                }
            }
            output.Submitted = true;
            return output;
        }

    }
}
