using AutoMapper;
using Credit.Admin.Application.Services.Interfaces;
using CREDIT.Core.Global;
using CREDIT.Integration.Core;
using CREDIT.Integration.Core.UnitOfWork;
using NQDI.Admin.Application.Dto;
using NQDI.Admin.Application.Dto.Notification;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace NQDI.Admin.Application.Services
{
    
    public class CustomerInvoiceService : ICustomerInvoice
    {
        private readonly GlobalInfo globalInfo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppSettingsConfiguration appSettings;
        public CustomerInvoiceService(IUnitOfWork unitOfWork, GlobalInfo globalInfo, AppSettingsConfiguration appSettings)
        {
            this._unitOfWork = unitOfWork;
            this.globalInfo = globalInfo;
            this.appSettings = appSettings;
        }
        public async Task<List<CustomerInvoiceDto>> GetAll(CancellationToken token)
        {
            
            var result = await _unitOfWork.CustomerInvoice.GetAllAsync(token);
            var list = Mapper.MapperObject.Mapper.Map<List<CustomerInvoiceDto>>(result);
            return list;
        }
      
    }

}
