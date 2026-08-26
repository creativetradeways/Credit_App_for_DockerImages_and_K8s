using CREDIT.Core.Dto;
using CREDIT.Core.Entities.Approval;
using CREDIT.Core.Entities.Dto;
using CREDIT.Core.Entities.NQDI.Statistics;
using CREDIT.Core.Enum;
using CREDIT.Core.Repositories.Base;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Repositories.Approval
{
    public interface IApprovementQueueRepository : IRepository<ApprovementQueue>
    {
        Task<ApprovementQueue> GetFirstOrDefault(string refId,  CancellationToken token);
        Task<ApprovementQueue> GetFirstOrDefault(long Id, CancellationToken token);

        Task<ApprovementQueue> GetQueueItemByExternalId(string externalId, CancellationToken token);
        Task<List<ApprovementQueue>> GetListOfQueueItemByProvider(int ProductTypeId, CancellationToken token);
        Task<List<ApprovementQueue>> GetListOfQueueItemByUserId(string userId, CancellationToken token);
        Task<ApprovementQueue> GetByClientId(string clientID, CancellationToken token);         
        Task<List<ApprovementQueue>> GetActiveFundings(string clientId, int CanGetFundingHours, CancellationToken token);
        Task<List<ApprovementQueue>> GetNewRequests(int? productTypeId, int? providerId, CancellationToken token);
        Task<List<ApprovementQueue>> GetDoneRequests(int? productTypeId, int? providerId, CancellationToken token);
        Task<List<ApprovementQueue>> GetCanceledRequests(int? productTypeId, int? providerId, CancellationToken token);
		Task<PagingOutput<ApprovementQueueDTO>> GetRequestsByProviderIdAsync(int? providerId, int pageNumber, int pageSize, string orderType, string orderByField, string productIds, CancellationToken token);
		Task<ApprovementQueueDTO> GetRequestByReferenceIdAsync(string referenceId,string productIds, CancellationToken token);
        Task<ApprovementQueue> GetQueueItemByExternalAndReferenceId(string externalId, string referenceId, CancellationToken token);
        Task<List<ApprovementQueue>> GetPendingFundingRequests(CancellationToken token);
        Task<ApprovementQueue> GetListOfLast24HoursQueueItemByUserIdProductId(string userId, int productTypeId, CancellationToken token);
        Task<int> UpdateRequestStatusByExternalIdAsync(string referenceId, string RejectionReason, RequestStatusEnum status, CancellationToken token);

        Task<bool> GetIsPaymentUsedByUserIdAsync(string userId, CancellationToken token);
        Task<int> UpdatePaymentStatusByExternalIdAsync(string externalId, bool isPaymentUsed, CancellationToken token);
        Task<PagingOutput<ApprovementQueueDTO>> GetRequestsByProviderUserIdAsync(int? providerId, int pageNumber, int pageSize, string orderType, string orderByField, string productIds, CancellationToken token);
        #region Statistics
        Task<RequestStatisticsResult> GetRequestStatisticsAsync(TimeFrame? timeFrame, int? timeValue,
            DateTime? startDate, DateTime? endDate, int providerId, CancellationToken token);
        Task<RequestStatisticsResult> GetRequestStatisticsByUserIDAsync(string UserID, int ProductType, CancellationToken token);

        #endregion

    }

}
