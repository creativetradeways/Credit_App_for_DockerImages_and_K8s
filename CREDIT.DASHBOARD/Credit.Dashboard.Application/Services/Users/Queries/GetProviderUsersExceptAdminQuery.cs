using CREDIT.Application.DTO.Dto.Users.Output;
using MediatR;
using System.Collections.Generic;

namespace Credit.Dashboard.Application.Services.Users.Queries
{
    public record GetProviderUsersExceptAdminQuery : IRequest<List<ProviderUsersOutputDto>>
    {
    }
}
