using NAQDI.AutoLeasing.Core.Dto.Integraion.Approval;
using NAQDI.AutoLeasing.Core.Dto.Integraion.Attachment;
using NAQDI.AutoLeasing.Core.Dto.Integraion.Funding;

namespace NAQDI.AutoLeasing.Core.Inegration.Funding
{
    public interface IFundingProvider
    {
        InitialFundingResponseDto GetInitialFunding(InitialFundingRequestDto request, string userId, string channel, string externalId);
        FundingResponseDto GetFunding(FundingRequestDto request, string userId, string channel, string externalId);
        FinalApprovalResponseDto GetFinalApprove(FinalApprovalRequestDto request, string userId, string channel, string externalId);
        SubmitAttachmentsResponseDto SubmitAttachments(SubmitAttachmentsRequestDto request, string userId, string channel, string externalId);

    }
}
