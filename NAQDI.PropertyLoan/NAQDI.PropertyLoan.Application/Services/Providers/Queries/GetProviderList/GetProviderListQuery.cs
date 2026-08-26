using MediatR;
using System.Collections.Generic;
using CREDIT.Application.DTO.Dto.Providers.Output;

namespace CREDIT.PropertyLoan.Application.Services.Providers.Queries.GetProviderList
{

    public record GetProviderListQuery( ) : IRequest<List<GetProviderListOutputDto>>
    {
    }
}
