using CREDIT.Application.DTO.Dto.CreditAssessment;
using CREDIT.Core.Dto.NQDI.Provider;
using MediatR;

namespace Credit.Dashboard.Application.Services.CreditAssessments.Commands
{
	public record SaveProviderSettingsCommand(CalculatorSettingsDto request) : IRequest<bool>
	{
	}
}
