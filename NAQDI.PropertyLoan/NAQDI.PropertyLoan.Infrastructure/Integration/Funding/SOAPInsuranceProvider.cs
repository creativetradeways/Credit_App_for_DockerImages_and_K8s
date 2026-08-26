using System;
using NAQDI.PropertyLoan.Core.Dto.Integraion;
using NAQDI.PropertyLoan.Core.Dto.Integraion.Approval;
using NAQDI.PropertyLoan.Core.Dto.Integraion.Attachment;
using NAQDI.PropertyLoan.Core.Dto.Integraion.Funding;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Providers;

namespace NAQDI.PropertyLoan.Infrastructure.Integration.Funding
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

        protected override ServiceDto<FundingResponseDto> SubmitFundingRequest(FundingRequestDto request, string userId, string channel, string externalId)
        {
            throw new NotImplementedException();
        }

        protected override ServiceDto<FinalApprovalResponseDto> SubmitFinalApprovalRequest(FinalApprovalRequestDto request, string userId, string channel, string externalId)
        {
            throw new NotImplementedException();
        }

        protected override ServiceDto<InitialFundingResponseDto> SubmitInitialFundingRequest(InitialFundingRequestDto request, string userId, string channel, string externalId)
        {
            throw new NotImplementedException();
        }

        protected override ServiceDto<SubmitAttachmentsResponseDto> SubmitAttachmentsRequest(SubmitAttachmentsRequestDto request, string userId, string channel, string externalId)
        {
            throw new NotImplementedException();
        }
    }
}
