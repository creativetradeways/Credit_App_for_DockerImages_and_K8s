using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Funding;

namespace CREDIT.Application.Contract.Services.Interface
{
    public interface ICommissionCalculator
    {

        Task<Invoice> CalculateCommission(FundingResponse userFunding, CancellationToken token, Invoice invoice);
    }
}
