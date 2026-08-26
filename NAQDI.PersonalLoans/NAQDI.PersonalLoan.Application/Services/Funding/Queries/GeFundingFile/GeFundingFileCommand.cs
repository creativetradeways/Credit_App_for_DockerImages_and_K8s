using MediatR;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Funding.Input;

namespace CREDIT.PersonalLoan.Application.Services.Funding.Queries.GeFundingFile
{
    public record GeFundingFileCommand(DownloadFundingDocumentInputDto input)
    : IRequest<byte[]>
    {
    }
}
