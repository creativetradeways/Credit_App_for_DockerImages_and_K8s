using MediatR;
using CREDIT.Application.DTO.Dto.Funding.Input;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Application.DTO.Dto.Inquiry.Input;
using CREDIT.Application.DTO.Dto.Inquiry.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Approval.Output;

namespace Credit.Dashboard.Application.Reports.Queries.NewRequests
{
    public class NewRequestsQuery : IRequest<List<RequestsOutputDTO>>
    {
        public int? ProductTypeId { get; set; }
        public int? ProviderId { get; set; }
    }
}
