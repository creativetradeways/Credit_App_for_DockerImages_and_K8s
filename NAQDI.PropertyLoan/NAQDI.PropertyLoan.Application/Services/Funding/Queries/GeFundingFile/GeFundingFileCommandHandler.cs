using MediatR;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Auth.Application.Services.FileServic.Commands.GetFile;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Helpers;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.UnitOfWork;
using CREDIT.Integration.Application.Services;
using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.Simah.InPut;
using CREDIT.Integration.Core.Dto.Integeration.Yakeen.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using CREDIT.Integration.Core.Entities.Integeration.Simah;
using CREDIT.PropertyLoan.Application.Services.UseCases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.PropertyLoan.Application.Services.Funding.Queries.GeFundingFile
{
    public class GeFundingFileCommandHandler : IRequestHandler<GeFundingFileCommand, byte[]>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;


        public GeFundingFileCommandHandler(
            IUnitOfWork unitOfWork,IMediator mediator )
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

            output = _mediator.Send(new GetFileQuery(attachment.AttachmentName),token).Result;
            if (output == null)
            {
                throw new AppException(ExceptionEnum.ItemNotFound);
            }
            return output;
        }

    }
}
