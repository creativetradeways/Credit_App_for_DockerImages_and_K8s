using MediatR;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.IBANClarification.Output;

namespace CREDIT.PersonalLoan.Application.Services.IBANClarification.Queries.GetIBANClarificationList
{
    public class GetIBANClarificationListQueryHandler : IRequestHandler<GetIBANClarificationListQuery, List<GetIBANClarificationListOutputDto>>
    { 
        private readonly IUnitOfWork _unitOfWork;        
        public GetIBANClarificationListQueryHandler(IUnitOfWork unitOfWork  )
        {
            _unitOfWork = unitOfWork;  
        }
        public async Task<List<GetIBANClarificationListOutputDto>> Handle(GetIBANClarificationListQuery request, CancellationToken token)
        {
            var output = new List<GetIBANClarificationListOutputDto>();
            var iBANClarifications = await _unitOfWork.IBANClarification.FindAsync(x => x.IsDeleted == false, token);
            if (iBANClarifications == null)
            {
                throw new AppException(ExceptionEnum.IBANNotFound);
            }
            output = Mapper.MapperObject.Mapper.Map<List<GetIBANClarificationListOutputDto>>(iBANClarifications);
            return output;

        }
    }
}
