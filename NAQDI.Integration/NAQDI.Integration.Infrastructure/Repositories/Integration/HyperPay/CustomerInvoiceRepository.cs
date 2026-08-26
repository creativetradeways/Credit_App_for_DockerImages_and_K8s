using CREDIT.Integration.Core.Entities.Integeration.HyperPay;
using CREDIT.Integration.Core.Repositories.Integration.HyperPay;
using CREDIT.Integration.Infrastructure.Data;
using CREDIT.Integration.Infrastructure.Repositories.Base;
using CREDIT.Integration.Core;
using Microsoft.EntityFrameworkCore;

namespace CREDIT.Integration.Infrastructure.Repositories.Integration.HyperPay
{
 
    public class CustomerInvoiceRepository : Repository<CustomerInvoice>, ICustomerInvoiceRepository
    {
        private readonly DbSet<CustomerInvoice> _customerInvoice;
        private readonly AppSettingsConfiguration _settings;
        public CustomerInvoiceRepository(NAQDIIntegrationContext _context, AppSettingsConfiguration settings) : base(_context)
        {
            _customerInvoice = context.Set<CustomerInvoice>();
            _settings = settings;
        }

        public async Task<CustomerInvoice?> GetByCheckOutIdAsync(string checkOutId, CancellationToken token)
        {
            return await _customerInvoice
                .Where(x => x.CheckOutId == checkOutId)
                .FirstOrDefaultAsync(token);
        }
    }

}
