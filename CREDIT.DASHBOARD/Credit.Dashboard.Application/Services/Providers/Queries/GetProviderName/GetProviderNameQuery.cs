using CREDIT.Application.DTO.Dto.Providers.Output;
using MediatR;

namespace Credit.Dashboard.Application.Services.Providers.Queries
{
	public record GetProviderNameQuery : IRequest<GetProviderNameDto>
	{
	}
}
