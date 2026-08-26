using Credit.Admin.Application.Dto.CustomerFeesDto;
using Credit.Admin.Application.Services.Interfaces;
using CREDIT.Core.Global;
using CREDIT.Integration.Core.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
namespace NQDI.Admin.Application.Services
{
    public class CustomerFeesService : ICustomerFees
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly GlobalInfo globalInfo;
        public CustomerFeesService(IUnitOfWork unitOfWork, GlobalInfo globalInfo)
        {
            this._unitOfWork = unitOfWork;
            this.globalInfo = globalInfo;
        }

        public async Task<List<CustomerFeesDto>> GetAll(CancellationToken token)
        {
            var data = await _unitOfWork.HyperPayAmount.GetAllAsync(token);
            var result = Mapper.MapperObject.Mapper.Map<List<CustomerFeesDto>>(data);
            return result;
        }

        public async Task<bool> UpdateCustomerFees(CustomerFeesDto request, CancellationToken token)
        {
            var data = await _unitOfWork.HyperPayAmount.GetAllAsync(token);
            var fees = data.Find(x => x.Id == request.Id);

            if (fees == null)
                return false;

            fees.Amount = request.Amount;
            fees.UpdateDate = DateTime.Now;
            fees.UpdateUser = globalInfo.UserName;  


            await _unitOfWork.CompleteAsync(token);

            return true;
        }
    }
}