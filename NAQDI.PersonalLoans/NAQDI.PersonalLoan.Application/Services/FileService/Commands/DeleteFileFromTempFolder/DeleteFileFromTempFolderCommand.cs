using MediatR;
using CREDIT.Application.DTO.Dto.Attachment.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.PersonalLoan.Application.Services.FileServic.Commands.DeleteFileFromTempFolder
{

    public record DeleteFileFromTempFolderCommand(string fileName) : IRequest<bool>
    {
    }
}
