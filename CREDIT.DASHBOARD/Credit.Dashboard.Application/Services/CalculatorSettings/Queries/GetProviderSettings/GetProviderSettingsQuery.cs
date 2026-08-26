using System.Collections.Generic;
using CREDIT.Application.DTO.Dto.CreditAssessment.Output;
using CREDIT.Core.Dto.NQDI.Provider;
using MediatR;

namespace Credit.Dashboard.Application.Services.CalculatorSettings.Queries.GetProviderSettings
{
    public record GetProviderSettingsQuery() : IRequest<List<CalculatorSettingsDto>>
	{
	}
}
