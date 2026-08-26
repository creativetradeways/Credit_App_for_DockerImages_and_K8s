using CREDIT.Core.Dto.Integraion.Approval;
using CREDIT.Core.Dto.Integraion.Attachment;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Enum;
using System.Threading;
using System.Threading.Tasks;

namespace CREDIT.Core.Inegration.Funding
{
    public interface IFundingProvider
    {
        InitialFundingResponseDto GetInitialFunding(InitialFundingRequestDto request, string userId, string channel, string externalId, ProductTypeEnum ProductTypeId, CancellationToken token);
        Task<FundingResponseDto> GetFunding(FundingRequestDto request, string userId, string channel, string externalId , ProductTypeEnum productType, CancellationToken token);
        FinalApprovalResponseDto GetFinalApprove(FinalApprovalRequestDto request, string userId, string channel, string externalId, ProductTypeEnum ProductTypeId, CancellationToken token);
        SubmitAttachmentsResponseDto SubmitAttachments(SubmitAttachmentsRequestDto request, string userId, string channel, string externalId , ProductTypeEnum ProductTypeId, CancellationToken token);

    }
}
