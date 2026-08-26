using CREDIT.Integration.Core.Dto.Nafath.Input;
using MediatR;

namespace CREDIT.Integration.Application.Services.Nafath.Queries.CallBack
{
    public record NafathCallBackQuery(NafathCallBackInput request) : IRequest
    {
    }
}
