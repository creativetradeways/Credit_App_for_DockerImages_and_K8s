using CREDIT.Core.Dto;
using MediatR;
using CREDIT.Core.Dto.NQDI;
using CREDIT.Core.Entities.Dto;

namespace Credit.Dashboard.Application.Services.Requests
{
	public record GetRequestsListQuery(PagingInput request) : IRequest<PagingOutput<ApprovementQueueDTO>>
	{
	}
}
