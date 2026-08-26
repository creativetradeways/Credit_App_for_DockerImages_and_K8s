using CREDIT.Application.DTO.Dto.Users.Output;
using CREDIT.Integration.Core.Entities.Integeration.Dakhlee;
using MediatR;
using System.Collections.Generic;

namespace Credit.Dashboard.Application.Services.Users.Queries
{
    public record GetUserFinancialsDetailsQuery(string clientid) : IRequest<DakhleeClient>
    {
    }
}
