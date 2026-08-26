using MediatR;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.UnitOfWork;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.IBANClarification.Output;

namespace CREDIT.PersonalLoan.Application.Services.IBANClarification.Queries.GetIBANCodeName
{
    public class GetIBANCodeNameQueryHandler : IRequestHandler<GetIBANCodeNameQuery, GetIBANClarificationListOutputDto>
    { 
        private readonly IUnitOfWork _unitOfWork;        
        public GetIBANCodeNameQueryHandler(IUnitOfWork unitOfWork  )
        {
            _unitOfWork = unitOfWork;  
        }
        public async Task<GetIBANClarificationListOutputDto> Handle(GetIBANCodeNameQuery request, CancellationToken token)
        {
            var output = new GetIBANClarificationListOutputDto();
            var iBANClarification = await _unitOfWork.IBANClarification.FindAsync(x => x.BankCode == request.code, token);
            if (iBANClarification == null)
            {
                throw new AppException(ExceptionEnum.IBANNotFound);
            }
            output = Mapper.MapperObject.Mapper.Map<GetIBANClarificationListOutputDto>(iBANClarification.FirstOrDefault());
            return output;
        }
    }
}
