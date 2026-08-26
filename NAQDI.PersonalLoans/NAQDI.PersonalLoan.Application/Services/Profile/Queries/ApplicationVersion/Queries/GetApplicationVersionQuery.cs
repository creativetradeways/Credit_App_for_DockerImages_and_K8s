using CREDIT.Application.DTO.Dto.Users.Output;
using MediatR;

namespace CREDIT.PersonalLoan.Application.Services.Profile.Queries.ApplicationVersion.Queries
{
    
    public record GetApplicationVersionQuery(string platform) : IRequest<ApplicationVersionDto>
    {
    }
}
