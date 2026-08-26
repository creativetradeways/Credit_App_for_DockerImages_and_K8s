using System;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Core.Dto.Integraion;
using CREDIT.Core.Dto.Integraion.Approval;
using CREDIT.Core.Dto.Integraion.Attachment;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Enum;

namespace CREDIT.Integeration.Application.Providers.Funding
{
    public class SoapInsuranceProvider : FundingProvider
    {
        public SoapInsuranceProvider(Provider bank) : base(bank)
        {
        }
        protected virtual string SubmitFundingRequest(string fundingRequestJson)
        {
            return null;
        }

        protected async override Task<ServiceDto<FundingResponseDto>> SubmitFundingRequest(FundingRequestDto request, string userId, string channel, string externalId, ProductTypeEnum ProductTypeId, CancellationToken token)
        {
            throw new NotImplementedException();
        }

        protected override ServiceDto<FinalApprovalResponseDto> SubmitFinalApprovalRequest(FinalApprovalRequestDto request, string userId, string channel, string externalId, ProductTypeEnum ProductTypeId, CancellationToken token)
        {
            throw new NotImplementedException();
        }

        protected override ServiceDto<InitialFundingResponseDto> SubmitInitialFundingRequest(InitialFundingRequestDto request, string userId, string channel, string externalId, ProductTypeEnum ProductTypeId, CancellationToken token)
        {
            throw new NotImplementedException();
        }

        protected override ServiceDto<SubmitAttachmentsResponseDto> SubmitAttachmentsRequest(SubmitAttachmentsRequestDto request, string userId, string channel, string externalId, ProductTypeEnum ProductTypeId, CancellationToken token)
        {
            throw new NotImplementedException();
        }
    }
}
