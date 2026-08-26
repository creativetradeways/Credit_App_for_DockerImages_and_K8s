using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Output;

namespace CREDIT.PropertyLoan.Application.Services.Inquiry.Commands.SubmitInquiry
{
    public record SubmitInquiryCommand(SubmitInquiryInputDto input)
    : IRequest<SubmitInquiryOutputDto>
    {
    }
}
