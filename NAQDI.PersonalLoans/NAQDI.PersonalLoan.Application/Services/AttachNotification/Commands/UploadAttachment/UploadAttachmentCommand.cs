using MediatR;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Attachment.Input;
using CREDIT.Application.DTO.Dto.Attachment.Output;

namespace CREDIT.PersonalLoan.Application.Services.AttachmentNotificationRequestC.Commands.UploadAttachment
{
 
    public record UploadAttachmentCommand(List<UploadAttachmentInputDto> input, int ProductTypeId) : IRequest<UploadAttachmentOutputDto>
    {
    }
}
