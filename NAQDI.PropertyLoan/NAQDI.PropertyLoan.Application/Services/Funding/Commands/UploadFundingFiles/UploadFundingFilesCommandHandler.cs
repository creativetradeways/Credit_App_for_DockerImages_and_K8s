using MediatR;
using CREDIT.Auth.Application.Services;
using CREDIT.Core;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.Notifications;
using CREDIT.Core.Repositories.Base;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.PropertyLoan.Application.Services.FileServic.Commands.CopyFileToActualFolder;
using CREDIT.PropertyLoan.Application.Services.FileServic.Commands.DeleteFileFromTempFolder;
using CREDIT.PropertyLoan.Application.Services.FileServic.Commands.GetActualAttachmentPath;
using CREDIT.PropertyLoan.Application.Services.FileServic.Commands.GetTempAttachmentPath;
using CREDIT.PropertyLoan.Application.Services.UseCases;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Auth.Core.Helpers;
using CREDIT.Application.DTO.Dto.Attachment.Output;

namespace CREDIT.PropertyLoan.Application.Services.Funding.Commands
{
    public class UploadFundingFilesCommandHandler : IRequestHandler<UploadFundingFilesCommand, UploadAttachmentOutputDto>
    {
        private readonly IUnitOfWork _unitOfWork;    
           
        private readonly IMediator _mediator;
        private readonly CREDIT.Auth.Core.UnitOfWork.IUnitOfWork _unitOfWorkAuth;
        private readonly IAuthOtpService _oTpService; 
        private readonly GlobalInfo _globalInfo;

        public UploadFundingFilesCommandHandler(IUnitOfWork unitOfWork,
            IRepository<User> userRepository,
            GlobalInfo globalInfo,     
            CREDIT.Auth.Core.UnitOfWork.IUnitOfWork unitOfWorkAuth,
            IAuthOtpService otpService )
        {
            _unitOfWork = unitOfWork;
            _globalInfo = globalInfo;          
              
            this._unitOfWorkAuth = unitOfWorkAuth;
            this._oTpService = otpService; 
        }
        public async Task<UploadAttachmentOutputDto> Handle(UploadFundingFilesCommand request, CancellationToken token)
        {
            var output = new UploadAttachmentOutputDto();           
            foreach (var item in request.input)
            {
                var response = await _unitOfWork.FundingResponse.GetFunding(item.ReferenceId, request.ProductTypeId, token);

                var filename = item.FileName;

                string temppath = await _mediator.Send(new GetTempAttachmentPathQuery(), token);
                string actualpath = await _mediator.Send(new GetActualAttachmentPathQuery(), token);
                var res = await _mediator.Send(new CopyFileToActualFolderCommand(filename, temppath, actualpath), token);
                if (res)
                {
                    await _mediator.Send(new DeleteFileFromTempFolderCommand(filename), token);
 
                    var attach = RequestedProviderAttachment.Create(item.ProviderId, item.AttachmentCode, _globalInfo.UserId,
                        null, null, item.ExternalId, item.ReferenceId);

                    attach.ActualFileName = filename;
                    attach.ActualPath = filename;
                    attach.IsUploaed = true;
                    attach.FundingResponseId = response.Id;
                    attach.CreateUserName = _globalInfo.UserName;
                    attach.CreateUser = _globalInfo.UserName;

                    await _unitOfWork.RequestedProviderAttachment.AddAsync(attach, token);

                    await _unitOfWork.CompleteAsync(token);
                }
            }

            output.Submitted = true;
            return output;

        }

       

    }
}
