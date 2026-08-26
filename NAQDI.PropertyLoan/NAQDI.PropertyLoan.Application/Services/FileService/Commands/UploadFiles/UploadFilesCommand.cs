using MediatR;
using Microsoft.AspNetCore.Http;
using CREDIT.Application.DTO.Dto.Attachment.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.PropertyLoan.Application.Services.FileServic.Commands.UploadFiles
{

    public record UploadFilesCommand(List<IFormFile> files) : IRequest<List<string>>
    {
    }
}
