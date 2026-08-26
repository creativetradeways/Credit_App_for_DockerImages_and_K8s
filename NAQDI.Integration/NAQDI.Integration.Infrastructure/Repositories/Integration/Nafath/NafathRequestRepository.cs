using Microsoft.EntityFrameworkCore;
using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Dto.Integeration.Nafath;
using CREDIT.Integration.Core.Entities.Integeration.Nafath;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Repositories.Integration.Nafath;
using CREDIT.Integration.Infrastructure.Data;
using CREDIT.Integration.Infrastructure.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Integration.Infrastructure.Repositories.Integration.Nafath
{
    public class NafathRequestRepository : Repository<NafathRequest>, INafathRequestRepository
    {
        private readonly DbSet<NafathRequest> _dbSet;
        private readonly GlobalInfo _globalInfo;

        public NafathRequestRepository(NAQDIIntegrationContext econtext, GlobalInfo globalInfo) : base(econtext)
        {
            _dbSet = context.Set<NafathRequest>();
            _globalInfo = globalInfo;
        }

        public int GetLastRejectedRequestsByUserId(string userId, int maxTries, CancellationToken token)
        {
            int oldRequestsCount = context.NafathRequests.
                Where(x => x.CreateUser == userId && x.Status == "Rejected" && x.CreateDate >= DateTime.Now.AddSeconds(-300)).
                OrderByDescending(x => x.CreateDate).Take(maxTries).Count();

            return oldRequestsCount;
        }
        public int GetLastRejectedRequestsByClientId(string clientId, int maxTries, CancellationToken token)
        {
            int oldRequestsCount = context.NafathRequests.
                Where(x => x.NationalId == clientId && x.Status == "Rejected" && x.CreateDate >= DateTime.Now.AddSeconds(-300)).
                OrderByDescending(x => x.CreateDate).Take(maxTries).Count();

            return oldRequestsCount;
        }
        public bool UserHasSuccessfulNfathCheckToday(string clientId, CancellationToken token)
        {
            //todo: remove static client id 
            bool value = context.NafathRequests.
                //Where(x => x.NationalId == "1000038552" && x.Status == "COMPLETED" && x.CreateDate.Date == DateTime.Now.Date && x.TransId != null && x.Random != null).Count() > 0;
                Where(x =>  x.Status == "COMPLETED" && x.CreateDate.Date == DateTime.Now.Date && x.TransId != null && x.Random != null).Count() > 0;

            return value;
        }
        public async Task<List<NafathRequest>> GetAllPending(CancellationToken token)
        {
            var data = await context.NafathRequests.Where(x => 
            (x.Status == null || x.Status == Status.WAITING.ToString()) && 
            x.CreateDate.AddSeconds(180) > DateTime.Now).
            OrderByDescending(x=>x.CreateDate).ToListAsync(token);
            return data;
        }

        public async Task<NafathRequest> GetNafathCompletedRequest(string nationalId, CancellationToken token)
        {
            var item = await context.NafathRequests.FirstOrDefaultAsync(x => x.NationalId == nationalId
             && x.Status == "COMPLETED", token);
            return item;
        }
        public async Task<NafathRequest> GetNafathCompletedRequestByTransId(string transId, CancellationToken token)
        {
            var item = await context.NafathRequests.FirstOrDefaultAsync(x => x.TransId == transId
             && x.Status == "COMPLETED", token);
            return item;
        }

        public async Task<NafathRequest> GetNafathRequest(string transId, CancellationToken token)
        {
            var item = await context.NafathRequests.FirstOrDefaultAsync(x => x.TransId == transId, token);
            return item;
        }

        public async Task<NafathRequest> GetNafathRequestByRequestId(string requestId, CancellationToken token)
        {
            var item = await context.NafathRequests.FirstOrDefaultAsync(x => x.RequestId == requestId , token);
            return item;
        }
    }
    }
