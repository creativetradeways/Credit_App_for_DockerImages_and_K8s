using System.IO;
using System.Threading.Tasks;
using CREDIT.Core.Repositories.Base;
using CREDIT.Core;
using CREDIT.Core.Enum;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Users;
using CREDIT.Core.Dto;
using Microsoft.AspNetCore.Http;
using System.Globalization;
using System.Linq;
using CREDIT.Core.Entities.IBANClarification;
using CREDIT.Core.Global;
using System.Collections.Generic;
using CREDIT.Core.UnitOfWork;
using CREDIT.Core.Dto.NQDI;
using CREDIT.Application.DTO.Dto.IBANClarification.Output;
using System.Threading;

namespace CREDIT.PersonalLoan.Application.Services.UseCases
{
    //public class IBANClarificationService : IIBANClarificationService
    //{
    //    private readonly IUnitOfWork _unitOfWork;
    //    private readonly CREDIT.Core.Global.GlobalInfo _globalInfo;

    //    public IBANClarificationService(IUnitOfWork unitOfWork, GlobalInfo globalInfo)  
    //    {
    //        _unitOfWork = unitOfWork;
    //        _globalInfo = globalInfo;
    //    }
 

    //    public async Task<List<GetIBANClarificationListOutputDto>> GetIBANClarificationList(CancellationToken token)
    //    {
    //        var output = new List<GetIBANClarificationListOutputDto>();
    //        var iBANClarifications =await _unitOfWork.IBANClarification.FindAsync(x => x.IsDeleted == false, token);
    //        if (iBANClarifications == null)
    //        {
    //            throw new AppException(ExceptionEnum.IBANNotFound);
    //        }
    //        output = Mapper.MapperObject.Mapper.Map<List<GetIBANClarificationListOutputDto>>(iBANClarifications);
    //        return output;
    //    }

    //    public async Task<GetIBANClarificationListOutputDto> GetIBANCodeName(string bankCode, CancellationToken token)
    //    {
    //        var output = new GetIBANClarificationListOutputDto();
    //        var iBANClarification =await _unitOfWork.IBANClarification.FindAsync(x => x.BankCode == bankCode ,token );
    //        if (iBANClarification == null)
    //        {
    //            throw new AppException(ExceptionEnum.IBANNotFound);
    //        }
    //        output = Mapper.MapperObject.Mapper.Map<GetIBANClarificationListOutputDto>(iBANClarification.FirstOrDefault());
    //        return output;
    //    }

    //    public Task<GetIBANClarificationListOutputDto> Update(GetIBANClarificationListOutputDto input)
    //    {
    //        throw new System.NotImplementedException();
    //    }
    //}
}
