using Microsoft.EntityFrameworkCore;
using CREDIT.Core;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Global;
using CREDIT.Core.Repositories.Approval;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Core.Entities.Dto;
using System.Collections.Generic;
using CREDIT.Core.Enum;

namespace CREDIT.Infrastructure.Repositories.Approval
{
    public class AgreementRepository : Repository<Agreement>, IAgreementRepository
    {
        private readonly DbSet<Agreement> _dbSet;
        private readonly GlobalInfo _globalInfo;
        private readonly AppSettingsConfiguration _settings;

        public AgreementRepository(NaqdiContext econtext, GlobalInfo globalInfo,
            AppSettingsConfiguration settings) : base(econtext)
        {
            _dbSet = Context.Set<Agreement>();
            this._globalInfo = globalInfo;
            this._globalInfo = globalInfo;
            _settings = settings;
        }

        public async Task<Agreement> GetByRefIdAsync(string referenceId, CancellationToken token)
        {
            return await Context.Agreements.FirstOrDefaultAsync(x => x.ReferenceId == referenceId, token);
        }

        public async Task<List<ContractDTO>> GetContractsByProvider(int? providerId, CancellationToken token)
        {
            return await BuildApprovementQueueQuery(providerId, null).ToListAsync();
        }

        public async Task<ContractDTO> GetContractByRefId(string referenceId, CancellationToken token)
        {
            return await BuildApprovementQueueQuery(null, referenceId).FirstOrDefaultAsync();
        }

        private IQueryable<ContractDTO> BuildApprovementQueueQuery(int? providerId, string? referenceId)
        {
            var query = from c in Context.Agreements
                        join q in Context.ApprovementQueue on c.ReferenceId equals q.ReferenceId
                        
                        join f in Context.FundingResponse on q.FundingResponseId equals f.Id
                        join u in Context.User on q.CreateUser equals u.CreateUser
                        join p in Context.ProductType on q.ProductTypeId equals p.Id
						where q.RequestStatus == RequestStatusEnum.Approved.ToString()
						where (providerId == null || q.ProviderId == providerId)
						where (referenceId == null || q.ReferenceId == referenceId)
                        
                        select new ContractDTO
                        {
                            Id = q.Id,
                            ProductTypeId = q.ProductTypeId,
                            ProcessedOn = q.ProccessedOn,                            
                            ExternalId = q.ExternalId,
                            ReferenceId = q.ReferenceId,

							LoanStartDate = f.LoanStartDate,
                            LoanEndDate = f.LoanEndDate,
                            AnnualInterest = f.AnnualInterest,
                            AmountFinancing = f.AmountFinancing,
                            TotalAmountFinancing = f.TotalAmountFinancing,
                            MonthlyPayment = f.MonthlyPayment,
                            ProfitRate = f.ProfitRate,
                            FinancePeriod = f.FinancePeriod,
                            
                            DownPayments = f.DownPayments,
                            FinalPayments = f.FinalPayments,
                            FirstPayment = f.FirstPayment,
                            Email = u.Email,
                            PhoneNumber = u.PhoneNumber,                           
                             
                            ProductTypeName = p.NameEn
                        };

            return query;
        }
    }
}
