using CREDIT.Core.Dto;
using MediatR;
using CREDIT.Core.Entities.Dto;
using CREDIT.Core.Dto.NQDI;

namespace Credit.Dashboard.Application.Services.Requests
{
	public record GetRequestDetailsQuery : IRequest<ApprovementQueueDTO>
	{
		public string ReferenceId { get; set; }
		public PagingInput Request { get; set; }

		public GetRequestDetailsQuery(PagingInput request, string referenceId)
		{
			Request = request;
			ReferenceId = referenceId;
		}
	}
}
