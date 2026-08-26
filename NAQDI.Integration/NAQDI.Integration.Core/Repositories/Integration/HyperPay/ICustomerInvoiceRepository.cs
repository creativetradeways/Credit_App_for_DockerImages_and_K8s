
using CREDIT.Integration.Core.Entities.Integeration.HyperPay;
using CREDIT.Integration.Core.Repositories.Base;


namespace CREDIT.Integration.Core.Repositories.Integration.HyperPay
{

    public interface ICustomerInvoiceRepository : IRepository<CustomerInvoice>
    {
        Task<CustomerInvoice> GetByCheckOutIdAsync(string checkOutId, CancellationToken token);

    }

}
