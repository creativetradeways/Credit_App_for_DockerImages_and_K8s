using MediatR;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Application.DTO.Dto.Profile.Input;
using CREDIT.Application.DTO.Dto.Profile.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Providers.Output;

namespace CREDIT.PersonalLoan.Application.Services.Providers.Queries.GetProviderList
{

    public record GetProviderListQuery( ) : IRequest<List<GetProviderListOutputDto>>
    {
    }
}
