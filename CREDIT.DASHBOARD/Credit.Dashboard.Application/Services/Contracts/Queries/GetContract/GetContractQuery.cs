using CREDIT.Core.Dto;
using MediatR;
using CREDIT.Core.Entities.Dto;
using CREDIT.Core.Dto.NQDI;

namespace Credit.Dashboard.Application.Services.Contracts.Queries.GetContract
{
	public record GetContractQuery : IRequest<ContractDTO>
	{
		public string ReferenceId { get; set; }
		
		public GetContractQuery(string referenceId)
		{
			ReferenceId = referenceId;
		}
	}
}
