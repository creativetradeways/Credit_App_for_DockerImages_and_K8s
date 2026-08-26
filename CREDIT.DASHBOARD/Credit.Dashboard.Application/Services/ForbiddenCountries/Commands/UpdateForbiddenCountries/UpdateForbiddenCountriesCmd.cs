using CREDIT.Application.DTO.Dto.CreditAssessment;
using MediatR;
using System.Collections.Generic;

namespace Credit.Dashboard.Application.Services.CreditAssessments.Commands
{
	public record UpdateForbiddenCountriesCmd(List<int> countriesIds) : IRequest<bool>
	{
	}
}
