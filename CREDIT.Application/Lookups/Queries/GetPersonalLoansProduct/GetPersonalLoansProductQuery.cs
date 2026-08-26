using CREDIT.Application.DTO.Dto.Lookup.Output;
using MediatR;

namespace CREDIT.Application.Lookups.Queries
{
	public class GetPersonalLoansProductQuery : IRequest<List<LookupOutputDto>>
	{
		public CancellationToken CancellationToken { get; }

		public GetPersonalLoansProductQuery(CancellationToken cancellationToken)
		{
			CancellationToken = cancellationToken;
		}
	}
}
