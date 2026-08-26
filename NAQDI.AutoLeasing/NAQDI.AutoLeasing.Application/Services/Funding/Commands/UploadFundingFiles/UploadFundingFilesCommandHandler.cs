using MediatR;
using CREDIT.Auth.Application.Services;
using CREDIT.AutoLeasing.Application.Services.FileServic.Commands.CopyFileToActualFolder;
using CREDIT.AutoLeasing.Application.Services.FileServic.Commands.DeleteFileFromTempFolder;
using CREDIT.AutoLeasing.Application.Services.FileServic.Commands.GetActualAttachmentPath;
using CREDIT.AutoLeasing.Application.Services.FileServic.Commands.GetTempAttachmentPath;
using CREDIT.AutoLeasing.Application.Services.UseCases;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Repositories.Base;
using CREDIT.Core.UnitOfWork;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Attachment.Output;

namespace CREDIT.AutoLeasing.Application.Services.Funding.Commands
{
    public class UploadFundingFilesCommandHandler : IRequestHandler<UploadFundingFilesCommand, UploadAttachmentOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;

        public UploadFundingFilesCommandHandler(IUnitOfWork unitOfWork,
            IMediator mediator)
        {
            _unitOfWork = unitOfWork;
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
                    throw new AppException(CREDIT.Core.Enum.ExceptionEnum.NoProviderRequestedFilesExisted);
                }
            }
            foreach (var item in requestedAttachmentsByProvider)
            {
                var filename = request.input.First(x => x.AttachmentCode == item.AttachmentCode).FileName;
                string temppath = await _mediator.Send(new GetTempAttachmentPathQuery(), token);
                string actualpath = await _mediator.Send(new GetActualAttachmentPathQuery(), token);
                var res = await _mediator.Send(new CopyFileToActualFolderCommand(item.ActualFileName, temppath, actualpath), token);
                if (res)
                {
                    await _mediator.Send(new DeleteFileFromTempFolderCommand(item.ActualFileName), token);
                    await _unitOfWork.RequestedProviderAttachment.SetRequestedFileIsUploaded((int)item.Id, token);
                    await _unitOfWork.CompleteAsync(token);
                }
            }
            output.Submitted = true;
            return output;
        }
    }
}
