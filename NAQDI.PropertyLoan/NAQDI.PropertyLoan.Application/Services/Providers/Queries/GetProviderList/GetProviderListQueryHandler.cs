using MediatR;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ExceptionEnum = CREDIT.Core.Enum.ExceptionEnum;
using CREDIT.Application.DTO.Dto.Providers.Output;

namespace CREDIT.PropertyLoan.Application.Services.Providers.Queries.GetProviderList
{
    public class GetProviderListQueryHandler : IRequestHandler<GetProviderListQuery, List<GetProviderListOutputDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetProviderListQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

        }

        public async Task<List<GetProviderListOutputDto>> Handle(GetProviderListQuery request, CancellationToken token)
        {
            var output = new List<GetProviderListOutputDto>();
            List<Provider> providers = await _unitOfWork.Provider.GetAllAsync(token);
            if (providers == null)
            {
                throw new AppException(ExceptionEnum.ProviderNotFound);
            }
            output = Mapper.MapperObject.Mapper.Map<List<GetProviderListOutputDto>>(providers.Where(x => x.IsDeleted == false && x.IsActive));
            return output;
        }
    }
}
