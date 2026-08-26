using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;
using MediatR;
using System.Collections.Generic;

namespace CREDIT.CreditCard.Application.Services.Funding.Commands.GetAllFinalFundings
{
	public record GetAllFinalFundingCommand(GetFundingInputDto input) : IRequest<List<GetAllFinalFundingOutputDto>>
	{
	}
}
