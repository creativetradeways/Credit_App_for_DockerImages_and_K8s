using MediatR;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using CREDIT.Application.DTO.Dto.Profile.Input;
using CREDIT.Application.DTO.Dto.Profile.Output;
using CREDIT.Application.DTO.Dto.Providers.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Lookup.Output;

namespace Credit.Dashboard.Application.Services.ForbiddenCountries.Queries.GetForbiddenCountries
{

    public record GetForbiddenCountriesQuery( ) : IRequest<List<GetForbiddenCountriesOutputDto>>
    {
    }
}
