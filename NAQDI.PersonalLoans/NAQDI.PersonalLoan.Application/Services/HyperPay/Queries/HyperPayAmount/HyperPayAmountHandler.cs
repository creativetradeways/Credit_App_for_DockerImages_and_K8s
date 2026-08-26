using CREDIT.Core.Global;

using CREDIT.Integration.Application.Services.Interfaces;
using CREDIT.Integration.Core.Dto.IDto;
using CREDIT.Integration.Core.Dto.Integeration.HyperPay.OutPut;
using CREDIT.Integration.Core.Inegration;
using CREDIT.Integration.Core.UnitOfWork;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.PersonalLoan.Application.Services.HyperPay.Queries.HyperPayAmount
{
    public class HyperPayAmountHandler : IRequestHandler<HyperPayAmountQuery, HyperPayAmountOutDTO>
    {
        private readonly IUnitOfWork _unitOfWork;
        public HyperPayAmountHandler(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }
        public async Task<HyperPayAmountOutDTO> Handle(HyperPayAmountQuery request, CancellationToken token)
        {
            var output = new HyperPayAmountOutDTO();
            var amount = await _unitOfWork.HyperPayAmount.GetAllAsync(token);
            output.Amount = amount.Where(item=>item.ProductTypeId==(int)request.input.ProductTypeId).FirstOrDefault().Amount;
            return output;
        }
    }


}

