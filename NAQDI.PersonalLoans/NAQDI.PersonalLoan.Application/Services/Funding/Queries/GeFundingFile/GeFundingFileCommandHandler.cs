using MediatR;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using CREDIT.PersonalLoan.Application.Services.FileServic.Commands.GetFile;
using CREDIT.PersonalLoan.Application.Services.UseCases;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.PersonalLoan.Application.Services.Funding.Queries.GeFundingFile
{
    public class GeFundingFileCommandHandler : IRequestHandler<GeFundingFileCommand, byte[]>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMediator  _mediator;

        public GeFundingFileCommandHandler(
            IUnitOfWork unitOfWork,
            IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _mediator = mediator;
        }
        public async Task<byte[]> Handle(GeFundingFileCommand request, CancellationToken token)
        {
            byte[] output;
            var fundingResponse = await _unitOfWork.FundingResponse.GetFunding(request.input.ReferenceId, Constants.ProductTypeId, token);
            if (fundingResponse == null)
            {
                throw new AppException(ExceptionEnum.ItemNotFound);
            }

            var attachment = await _unitOfWork.FundingResponseAttachment.GetFirstOrDefault(fundingResponse.Id, request.input.AttachmentCode, token);
            if (attachment == null)
            {
                throw new AppException(ExceptionEnum.ItemNotFound);
            }

            output = await _mediator.Send(new GetFileQuery(attachment.AttachmentName), token);
            if (output == null)
            {
                throw new AppException(ExceptionEnum.ItemNotFound);
            }
            return output;
        }

    }
}
