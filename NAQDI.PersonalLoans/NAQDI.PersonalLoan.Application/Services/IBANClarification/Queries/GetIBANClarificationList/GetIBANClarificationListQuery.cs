using MediatR;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Application.DTO.Dto.Profile.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.IBANClarification.Output;

namespace CREDIT.PersonalLoan.Application.Services.IBANClarification.Queries.GetIBANClarificationList
{
    public record GetIBANClarificationListQuery() : IRequest<List<GetIBANClarificationListOutputDto>>
    {
    }
}
