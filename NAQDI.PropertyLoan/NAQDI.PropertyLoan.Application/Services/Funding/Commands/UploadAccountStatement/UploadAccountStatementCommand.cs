using MediatR;
using Microsoft.AspNetCore.Http;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Funding.Output;

namespace CREDIT.PropertyLoan.Application.Services.Funding.Commands
{
    public record UploadAccountStatementCommand(IFormFile file, string referenceId)
    : IRequest<UploadAccountStatementOutputDto>
    {
    }
}
