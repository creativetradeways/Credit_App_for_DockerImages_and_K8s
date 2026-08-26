using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Global;
using CREDIT.Core.Repositories.Inquiry;
using CREDIT.Infrastructure.Data;
using CREDIT.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Infrastructure.Repositories.Inquiry
{

    public class InquiryRequestRepository : Repository<InquiryRequest>, IInquiryRequestRepository
    {
        private readonly DbSet<InquiryRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public InquiryRequestRepository(NaqdiContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = Context.Set<InquiryRequest>();
            this._globalInfo = globalInfo;
        }

        public async Task<RBDataModels> GetRBDataMapping(int EducationId, int SocialStatusId, int SecondaryIncomeTypeId, int selectedMilitaryRank, CancellationToken token)
        {
            //var data = from a in Context.Education
            //           where a.Id == EducationId
            //           let b = Context.SocialStatus.Where(x => x.Id == SocialStatusId).FirstOrDefault()
            //           let c = Context.SecondaryIncomeType.Where(x => x.Id == SecondaryIncomeTypeId).FirstOrDefault()
            //           select new
            //           {
            //               Education = a.Code,
            //               SocialStatus = b.NameEn,
            //               SecondaryIncomeType = c.NameEn
            //           };

            //RBDataModels model = new RBDataModels();
            //model.SocialStatus = data.ToList().FirstOrDefault().SocialStatus;
            //model.SecondaryIncomeType = data.ToList().FirstOrDefault().SecondaryIncomeType;
            //model.Education = data.ToList().FirstOrDefault().Education;
            //return  model;

            //var result = await (
            //      from e in Context.Education
            //      from s in Context.SocialStatus
            //      from i in Context.SecondaryIncomeType
            //      from a in Context.MilitaryJobTitle
            //      join b in Context.MilitaryJobTitleRiaydhBankMapping
            //          on a.Id equals b.MilitaryJobTitleId
            //      join c in Context.MilitaryJobTitleRiaydhBank
            //          on b.MilitaryJobTitleRiaydhBankId equals c.Id
            //      where e.Id == EducationId
            //            && s.Id == SocialStatusId
            //            && i.Id == SecondaryIncomeTypeId
            //            && a.Id == selectedMilitaryRank
            //      select new RBDataModels
            //      {
            //          Education = e.Code,
            //          SocialStatus = s.NameEn,
            //          SecondaryIncomeType = i.NameEn,
            //          MilitaryRank=c.Id,
            //          MilitaryRankDescription=c.NameEn
            //      }
            //  ).FirstOrDefaultAsync(token);
                    var query =
            from e in Context.Education
            from s in Context.SocialStatus
            from i in Context.SecondaryIncomeType
            from a in Context.MilitaryJobTitle
            join b in Context.MilitaryJobTitleRiaydhBankMapping
                on a.Id equals b.MilitaryJobTitleId
            join c in Context.MilitaryJobTitleRiaydhBank
                on b.MilitaryJobTitleRiaydhBankId equals c.Id
            where e.Id == EducationId
                  && s.Id == SocialStatusId
                  && i.Id == SecondaryIncomeTypeId
                  && (selectedMilitaryRank == 0 || a.Id == selectedMilitaryRank)
            select new RBDataModels
            {
                Education = e.Code,
                SocialStatus = s.NameEn,
                SecondaryIncomeType = i.NameEn,
                MilitaryRank = selectedMilitaryRank == 0 ? 0 : c.Id,
                MilitaryRankDescription = selectedMilitaryRank == 0 ? null : c.NameEn
            };
        
            var result = await query.FirstOrDefaultAsync(token);

            return result ?? new RBDataModels(); // return default if not found

        }
        public async Task<List<InquiryRequest>> GetInquiriesForClient(string clientId, CancellationToken token)
        {
            return await Context.InquiryRequest.Where(p => p.ClientId == clientId)
                .OrderByDescending(x => x.CreateDate)
                .ToListAsync(token);
        }

        public async Task<InquiryRequest> GetFirstOrDefault(string external, string clientId, int productTypeId, CancellationToken token)
        {
            return await Context.InquiryRequest.AsNoTracking()
                .Include(x => x.JobSector)
                .Include(x => x.VehicleModel)
                .Include(x => x.VehicleMaker)
                .Where(p => p.ClientId == clientId && p.ExternalId == external && p.ProductTypeId == productTypeId).FirstOrDefaultAsync(token);
        }

        public async Task<InquiryRequest> GetLastInquiryForClient(string clientId, int ProductTypeId, CancellationToken token)
        {
            return await Context.InquiryRequest.Where(p => p.ClientId == clientId)//&& p.ProductTypeId == ProductTypeId
                .OrderByDescending(x => x.CreateDate)
                .FirstOrDefaultAsync(token);
        }

        public async Task<InquiryRequest> GetFirstOrDefault(string external, int ProductTypeId, CancellationToken token)
        {
            return await Context.InquiryRequest.
                Include(x => x.MilitaryJobTitle).
                Include(x => x.JobSector).
                Include(x => x.VehicleModel).ThenInclude(x => x.VehicleMaker).
                Where(p => p.ExternalId == external && p.ProductTypeId == ProductTypeId).Include(x => x.PersonalLoansProduct).FirstOrDefaultAsync(token);
        }

        public async Task<InquiryRequest> GetInquiryRequestByProductID(int productId, string clientId, CancellationToken token)
        {
            return await Context.InquiryRequest.Include(x => x.VehicleModel).ThenInclude(x => x.VehicleMaker).Where(p => p.ClientId == clientId && p.ProductTypeId == productId)
                .OrderByDescending(x => x.CreateDate).FirstOrDefaultAsync(token);
        }

        public async Task<InquiryRequest> GetLastInquiryWithRelatedDataForClient(string clientId, int ProductTypeId, CancellationToken token)
        {
            return await Context.InquiryRequest.Include(x => x.VehicleModel).ThenInclude(x => x.VehicleMaker).Where(p => p.ClientId == clientId && p.ProductTypeId == ProductTypeId)
                .OrderByDescending(x => x.CreateDate).FirstOrDefaultAsync(token);
        }
    }


}
