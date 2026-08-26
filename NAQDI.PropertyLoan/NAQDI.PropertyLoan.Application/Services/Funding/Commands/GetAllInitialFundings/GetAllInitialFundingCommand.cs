using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;
using MediatR;
using System.Collections.Generic;

namespace CREDIT.PropertyLoan.Application.Services.Funding.Commands.GetAllInitialFundings
{
	public record GetAllInitialFundingCommand(GetInitialFundingInputDto input)
	: IRequest
	{
	}
}
