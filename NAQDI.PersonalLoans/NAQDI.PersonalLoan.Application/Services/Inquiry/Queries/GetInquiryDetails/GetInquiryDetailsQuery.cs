using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Output;

namespace CREDIT.PersonalLoan.Application.Services.Inquiry.Queries.GetInquiryDetails
{
    public record GetInquiryDetailsQuery(GetInquiryDetailsInputDto input)
        : IRequest<InitInquiryOutputDto>
    {
    }
}
