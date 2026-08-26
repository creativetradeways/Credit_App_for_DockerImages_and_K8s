using MediatR;

namespace CREDIT.PersonalLoan.Application.Services.Profile.Queries.ApplicationVersion.Command
{
    public record UpdateApplicationVersionQuery(string platform,string version) : IRequest<bool>
    {
    }
}
