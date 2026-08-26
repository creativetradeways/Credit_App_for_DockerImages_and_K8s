using System;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Core.Dto.Integraion;
using CREDIT.Core.Dto.Integraion.Approval;
using CREDIT.Core.Dto.Integraion.Attachment;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Enum;
using CREDIT.Core.Inegration.Funding;

namespace CREDIT.Integeration.Application.Providers.Funding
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
        public virtual InitialFundingResponseDto GetInitialFunding(InitialFundingRequestDto request, string userId, string channel, string externalId, ProductTypeEnum ProductTypeId, CancellationToken token)
        {
            InitialFundingResponseDto result = new InitialFundingResponseDto();
            try
            {
                request = HandleGetInitialFundingRequest(request);
                var response = SubmitInitialFundingRequest(request, userId, channel, externalId , ProductTypeId, token).Output;
                if (response == null)
                    return null;
                result = GetInitialfundingResponseObject(response);
                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.ToString());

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
        protected abstract ServiceDto<InitialFundingResponseDto> SubmitInitialFundingRequest(InitialFundingRequestDto request, string userId, string channel, string externalId , ProductTypeEnum ProductTypeId, CancellationToken token);

        #endregion

        #region Get Funding
        public virtual async Task<FundingResponseDto> GetFunding(FundingRequestDto request, string userId, string channel, string externalId, ProductTypeEnum ProductTypeId, CancellationToken token)
        {
            FundingResponseDto result = new FundingResponseDto();
            try
            {
                request = HandleGetFundingRequest(request);
                var response = await SubmitFundingRequest(request, userId, channel, externalId,  ProductTypeId, token);
                if (response == null)
                    return null;
                result = GetfundingResponseObject(response.Output);
                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.ToString());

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
        protected abstract Task<ServiceDto<FundingResponseDto>> SubmitFundingRequest(FundingRequestDto request, string userId, string channel, string externalId, ProductTypeEnum ProductTypeId,  CancellationToken token);

        #endregion

        #region Get Final Approval
        public  virtual FinalApprovalResponseDto GetFinalApprove(FinalApprovalRequestDto request, string userId, string channel, string externalId, ProductTypeEnum ProductTypeId, CancellationToken token)
        {
            FinalApprovalResponseDto result = new FinalApprovalResponseDto();
            try
            {
                request = HandleFinalApprovalRequest(request);
                var response = SubmitFinalApprovalRequest(request, userId, channel, externalId, ProductTypeId, token).Output;
                if (response == null)
                    return null;
                result = GetFinalApprovalResponseObject(response);
                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.ToString());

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
        protected abstract ServiceDto<FinalApprovalResponseDto> SubmitFinalApprovalRequest(FinalApprovalRequestDto request, string userId, string channel, string externalId, ProductTypeEnum ProductTypeId, CancellationToken token);

        #endregion


        #region Submit Attachmnet
        public SubmitAttachmentsResponseDto SubmitAttachments(SubmitAttachmentsRequestDto request, string userId, string channel, string externalId, ProductTypeEnum ProductTypeId, CancellationToken token)
        {
            SubmitAttachmentsResponseDto result = new SubmitAttachmentsResponseDto();
            try
            {
                request = HandleSubmitAttachmentsRequest(request);
                var response = SubmitAttachmentsRequest(request, userId, channel, externalId, ProductTypeId, token).Output;
                if (response == null)
                    return null;
                result = GetSubmitAttachmentsResponseObject(response);
                return result;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.ToString());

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
        protected abstract ServiceDto<SubmitAttachmentsResponseDto> SubmitAttachmentsRequest(SubmitAttachmentsRequestDto request, string userId, string channel, string externalId, ProductTypeEnum ProductTypeId, CancellationToken token);

        #endregion
    }
}
