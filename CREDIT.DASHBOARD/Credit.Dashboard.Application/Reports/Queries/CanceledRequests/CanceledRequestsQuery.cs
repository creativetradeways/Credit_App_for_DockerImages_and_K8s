using MediatR;
using System.Collections.Generic;
using CREDIT.Application.DTO.Dto.Approval.Output;

namespace Credit.Dashboard.Application.Reports.Queries.NewRequests
{
    public class CanceledRequestsQuery : IRequest<List<RequestsOutputDTO>>
    {
        public int? ProductTypeId { get; set; }
        public int? ProviderId { get; set; }
    }
}
