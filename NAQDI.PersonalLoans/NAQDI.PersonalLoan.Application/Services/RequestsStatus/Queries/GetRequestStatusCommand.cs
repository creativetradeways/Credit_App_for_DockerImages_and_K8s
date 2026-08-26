using CREDIT.Application.DTO.Dto.Statistics.Output;
using MediatR;


namespace CREDIT.PersonalLoan.Application.Services.RequestsStatus.Queries
{

    public record GetRequestStatusCommand() : IRequest<RequestStatisticsResultOutput>
    { 
    }
}

