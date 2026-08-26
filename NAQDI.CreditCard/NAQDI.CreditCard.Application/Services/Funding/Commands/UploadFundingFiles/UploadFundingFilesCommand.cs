using MediatR;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Attachment.Input;
using CREDIT.Application.DTO.Dto.Attachment.Output;

namespace CREDIT.CreditCard.Application.Services.Funding.Commands.UploadFundingFiles
{
    public record UploadFundingFilesCommand(List<UploadFundingAttachmentInputDto> input)
    : IRequest<UploadAttachmentOutputDto>
    {
    }
}
