using CREDIT.Core.Dto;
using MediatR;
using CREDIT.Core.Dto.NQDI;
using CREDIT.Core.Entities.Dto;
using System.Collections.Generic;

namespace Credit.Dashboard.Application.Services.Contracts.Queries.GetContracts
{
	public record GetContractsListQuery() : IRequest<List<ContractDTO>>
	{
	}
}
