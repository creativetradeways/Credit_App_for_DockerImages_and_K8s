using CREDIT.Application.DTO.Dto.Lookup.Output;
using MediatR;

namespace CREDIT.Application.Lookups.Queries
{
	public class GetJobSectorQuery : IRequest<List<LookupOutputDto>>
	{
		public string ClientTypeId { get; }

		public GetJobSectorQuery(string clientTypeId)
		{
			ClientTypeId = clientTypeId;
		}
	}
}
