using CREDIT.Application.DTO.Dto.Statistics.Input;
using CREDIT.Application.DTO.Dto.Statistics.Output;
using MediatR;

namespace Credit.Dashboard.Application.Services.Statistics.Queries
{
	public record GetRequestStatisticsQuery(StatisticsFilterInput filter) : IRequest<RequestStatisticsResultOutput>
	{
	}
}
