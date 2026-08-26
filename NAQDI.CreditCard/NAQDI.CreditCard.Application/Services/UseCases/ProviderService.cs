using CREDIT.Core.Entities. Providers;
using CREDIT.Core.Enum;
using CREDIT. Core.Global;
using  CREDIT.CreditCard.Application.Services.UseCases;
using CREDIT. Core.UnitOfWork;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using CREDIT.Application.DTO.Dto.Providers.Output;

namespace  CREDIT.CreditCard.Application.Services.UseCases
{
    //public class ProviderService :   IProviderService
    //{
    //    private readonly IUnitOfWork _unitOfWork;
    //    private readonly GlobalInfo _globalInfo;

    //    public ProviderService(IUnitOfWork unitOfWork, GlobalInfo globalInfo)  
    //    {
    //        _unitOfWork = unitOfWork;
    //        _globalInfo = globalInfo;
    //    }
    //    public async Task<List<GetProviderListOutputDto>> GetProviderList(CancellationToken token)
    //    {
    //        var output = new List<GetProviderListOutputDto>();
    //        List<Provider> providers = await _unitOfWork.Provider.GetAllAsync(token);
    //        if (providers == null)
    //        {
    //            throw new AppException(ExceptionEnum.ProviderNotFound);
    //        }
    //        output = Mapper.MapperObject.Mapper.Map<List<GetProviderListOutputDto>>(providers.Where(x => x.IsDeleted ==false));
    //        return output;
    //    }


    //}
}
