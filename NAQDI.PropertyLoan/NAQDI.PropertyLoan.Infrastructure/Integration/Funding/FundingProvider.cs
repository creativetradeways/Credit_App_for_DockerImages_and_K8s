using System;
using NAQDI.PropertyLoan.Core.Dto.Integraion;
using NAQDI.PropertyLoan.Core.Dto.Integraion.Approval;
using NAQDI.PropertyLoan.Core.Dto.Integraion.Attachment;
using NAQDI.PropertyLoan.Core.Dto.Integraion.Funding;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Providers;
using NAQDI.PropertyLoan.Core.Inegration.Funding;

namespace NAQDI.PropertyLoan.Infrastructure.Integration.Funding
{
    public abstract class FundingProvider : IFundingProvider
    {

        #region Properties
        public IServiceProvider ServiceProvider;
        public Provider Provider;
        
        public FundingProvider(Provider provider)
        {
            this.Provider = provider; 
        }
        #endregion

        #region Get Initial Funding
        public InitialFundingResponseDto GetInitialFunding(InitialFundingRequestDto request, string userId, string channel, string externalId)
        {
            InitialFundingResponseDto result = new InitialFundingResponseDto();
            try
            {
                request = HandleGetInitialFundingRequest(request);
                var response = SubmitInitialFundingRequest(request, userId, channel, externalId).Output;
                if (response == null)
                    return null;
                result = GetInitialfundingResponseObject(response);
                return result;
            }
            catch (Exception ex)
            {
                return result;
            }
        }
        protected virtual InitialFundingResponseDto GetInitialfundingResponseObject(InitialFundingResponseDto response)
        {
            return response;
        }
        protected virtual InitialFundingRequestDto HandleGetInitialFundingRequest(InitialFundingRequestDto request)
        {
            return request;
        }
        protected abstract ServiceDto<InitialFundingResponseDto> SubmitInitialFundingRequest(InitialFundingRequestDto request, string userId, string channel, string externalId);

        #endregion

        #region Get Funding
        public FundingResponseDto GetFunding(FundingRequestDto request, string userId, string channel, string externalId)
        {
            FundingResponseDto result = new FundingResponseDto();
            try
            {
                request = HandleGetFundingRequest(request);
                var response = SubmitFundingRequest(request, userId, channel, externalId).Output;
                if (response == null)
                    return null;
                result = GetfundingResponseObject(response);
                return result;
            }
            catch (Exception ex)
            {
                return result;
            }
        }
        protected virtual FundingResponseDto GetfundingResponseObject(FundingResponseDto response)
        {
            return response;
        }
        protected virtual FundingRequestDto HandleGetFundingRequest(FundingRequestDto request)
        {
            return request;
        }
        protected abstract ServiceDto<FundingResponseDto> SubmitFundingRequest(FundingRequestDto request, string userId, string channel, string externalId);

        #endregion

        #region Get Final Approval
        public FinalApprovalResponseDto GetFinalApprove(FinalApprovalRequestDto request, string userId, string channel, string externalId)
        {
            FinalApprovalResponseDto result = new FinalApprovalResponseDto();
            try
            {
                request = HandleFinalApprovalRequest(request);
                var response = SubmitFinalApprovalRequest(request, userId, channel, externalId).Output;
                if (response == null)
                    return null;
                result = GetFinalApprovalResponseObject(response);
                return result;
            }
            catch (Exception ex)
            {
                 return result;
            }
        }
        protected virtual FinalApprovalResponseDto GetFinalApprovalResponseObject(FinalApprovalResponseDto response)
        {
            return response;
        }
        protected virtual FinalApprovalRequestDto HandleFinalApprovalRequest(FinalApprovalRequestDto request)
        {
            return request;
        }
        protected abstract ServiceDto<FinalApprovalResponseDto> SubmitFinalApprovalRequest(FinalApprovalRequestDto request, string userId, string channel, string externalId);

        #endregion


        #region Submit Attachmnet
        public SubmitAttachmentsResponseDto SubmitAttachments(SubmitAttachmentsRequestDto request, string userId, string channel, string externalId)
        {
            SubmitAttachmentsResponseDto result = new SubmitAttachmentsResponseDto();
            try
            {
                request = HandleSubmitAttachmentsRequest(request);
                var response = SubmitAttachmentsRequest(request, userId, channel, externalId).Output;
                if (response == null)
                    return null;
                result = GetSubmitAttachmentsResponseObject(response);
                return result;
            }
            catch (Exception ex)
            {
                return result;
            }
        }
        protected virtual SubmitAttachmentsResponseDto GetSubmitAttachmentsResponseObject(SubmitAttachmentsResponseDto response)
        {
            return response;
        }
        protected virtual SubmitAttachmentsRequestDto HandleSubmitAttachmentsRequest(SubmitAttachmentsRequestDto request)
        {
            return request;
        }
        protected abstract ServiceDto<SubmitAttachmentsResponseDto> SubmitAttachmentsRequest(SubmitAttachmentsRequestDto request, string userId, string channel, string externalId);

        #endregion
    }
}
