using MediatR;
using CREDIT.Application.DTO.Dto.Funding.Output;
using CREDIT.Core;
using CREDIT.Core.Entities.Funding;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Core.Entities.Approval;
using CREDIT.Application.DTO.Dto.Approval.Output;

namespace Credit.Dashboard.Application.Reports.Queries.NewRequests
{
    public class CanceledRequestsQueryHandler : IRequestHandler<CanceledRequestsQuery, List<RequestsOutputDTO>>
    {
        private readonly IUnitOfWork _unitOfWork; 
        private readonly AppSettingsConfiguration _settings;

        public CanceledRequestsQueryHandler(
            IUnitOfWork unitOfWork, 
            AppSettingsConfiguration settings)
        {
            _unitOfWork = unitOfWork; 
            _settings = settings;
        }
        public async Task<List<RequestsOutputDTO>> Handle(CanceledRequestsQuery request, CancellationToken token)
        {
            List<ApprovementQueue> lst = await _unitOfWork.ApprovementQueue.GetCanceledRequests(
                request.ProductTypeId, 
                request.ProviderId, token);

            List<RequestsOutputDTO> lst_output = new List<RequestsOutputDTO>();
            foreach (ApprovementQueue item in lst)
            {
                lst_output.Add(new RequestsOutputDTO { 
                ProviderId = item.ProviderId,
                Provider = item.ProviderName,

                ProductTypeId = item.ProductTypeId,
                ProductType = item.ProductType.NameEn,

                CreateDate = item.CreateDate,
                ProccessedOn = item.ProccessedOn,
                });
            }

            return lst_output;
        }
    }
}
