using CREDIT.Application.DTO.Dto.Lookup.Output;
using MediatR;

namespace CREDIT.Application.Lookups.Queries
{
	public class GetMilitaryJobTitleQuery : IRequest<List<LookupOutputDto>>
	{
	}
}
