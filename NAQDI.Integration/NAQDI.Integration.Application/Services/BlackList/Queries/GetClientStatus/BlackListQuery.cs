using MediatR;
using CREDIT.Integration.Core.Dto.BlackList;
using CREDIT.Integration.Core.Dto.IDto;

namespace CREDIT.Integration.Application.Services.BlackList.Queries.GetClientStatus
{
    public record BlackListQuery(string clientId, string channel, string lang) : IRequest<BaseOutput<GetClientStatusOutput>>
    {
    }
}
