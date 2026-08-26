using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using NAQDI.PropertyLoan.Core.Dto.Integraion;
using NAQDI.PropertyLoan.Core.Dto.Integraion.Approval;
using NAQDI.PropertyLoan.Core.Dto.Integraion.Attachment;
using NAQDI.PropertyLoan.Core.Dto.Integraion.Funding;
using NAQDI.PropertyLoan.Core.Entities.PropertyLoan.Providers;
using NAQDI.PropertyLoan.Core.Helpers;
using NAQDI.PropertyLoan.Core.Inegration.Funding;
using NAQDI.PropertyLoan.Core.UnitOfWork;
using Newtonsoft.Json;

namespace NAQDI.PropertyLoan.Infrastructure.Integration.Funding
{
    public class RestfulInsuranceProvider : FundingProvider
    {
        #region fields and ctor
        private readonly IHttpClient _httpClient;
        private readonly IUtilities _utilities;
        private readonly IFundingProviderLogFactory _providerLogFactory;
        private readonly IUnitOfWorkLog _unitOfWorkLog;

        public RestfulInsuranceProvider(Provider provider,
            IUtilities utilities,
            IFundingProviderLogFactory providerLogFactory,
            IHttpClient httpClient,
            IUnitOfWorkLog unitOfWorkLog) : base(provider)
        {
            this._utilities = utilities;
            this._providerLogFactory = providerLogFactory;
            this._httpClient = httpClient;
            this._unitOfWorkLog = unitOfWorkLog;
        }
        #endregion

        #region Get Funding Service
        protected override ServiceDto<InitialFundingResponseDto> SubmitInitialFundingRequest(InitialFundingRequestDto request, string userId, string channel, string externalId)
        {
            var log = _providerLogFactory.InitServiceLog(Provider);
            ServiceDto<InitialFundingResponseDto> output = new ServiceDto<InitialFundingResponseDto>();
            try
            {
                log.ReferenceId = request.ReferenceId;
                log.ExternalId = externalId;
                log.Request = JsonConvert.SerializeObject(request);
                log.Method = "GetInitialFunding";
                log.ProviderId = Provider.Id;
                log.ProviderName = Provider.Key;
                log.CreateUser = userId;
                log.Channel = channel;
                log.ServiceUrl = Provider.InitialQuotaionUrl;
                _utilities.InitiateSslTrust();
                Task<HttpResponseMessage> postTask = _httpClient.PostAsync(Provider.InitialQuotaionUrl, request, Provider.Token, authorizationMethod: "Bearer");

                DateTime dtBeforeCalling = DateTime.Now;
                postTask.Wait();
                DateTime dtAfterCalling = DateTime.Now;
                log.ServiceResponseTimeInSeconds = dtAfterCalling.Subtract(dtBeforeCalling).Seconds.ToString();
                HttpResponseMessage response = postTask.Result;
                if (response == null)
                {
                    output.ErrorCode = ServiceDto<InitialFundingResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response is null";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    _providerLogFactory.SaveServiceLog(log);
                    return output;
                }
                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    output.ErrorCode = ServiceDto<InitialFundingResponseDto>.ErrorCodes.ServiceError;
                    output.ErrorDescription = "Service returned bad request.";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    _providerLogFactory.SaveServiceLog(log);
                    return output;
                }
                if (response.Content == null)
                {
                    output.ErrorCode = ServiceDto<InitialFundingResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response.Content is Null";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    log.Response = JsonConvert.SerializeObject(response);
                    _providerLogFactory.SaveServiceLog(log);
                    return output;
                }
                if (string.IsNullOrEmpty(response.Content.ReadAsStringAsync().Result))
                {
                    output.ErrorCode = ServiceDto<InitialFundingResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response.Content.ReadAsStringAsync().Result is null";
                    log.ErrorCode = output.ErrorCode.ToString(); ;
                    log.ErrorDescription = output.ErrorDescription;
                    log.Response = JsonConvert.SerializeObject(response);
                    _providerLogFactory.SaveServiceLog(log);
                    return output;
                }
                log.Response = response.Content.ReadAsStringAsync().Result;
                var responseModel = JsonConvert.DeserializeObject(log.Response);
                var fundingServiceResponse = JsonConvert.DeserializeObject<InitialFundingResponseDto>(response.Content.ReadAsStringAsync().Result);
                if (fundingServiceResponse != null && fundingServiceResponse.Errors != null &&
                    fundingServiceResponse.Errors.Count > 0)
                {
                    StringBuilder servcieErrors = new StringBuilder();
                    StringBuilder servcieErrorsCodes = new StringBuilder();
                    foreach (var error in fundingServiceResponse.Errors)
                    {
                        servcieErrors.AppendLine("Error Code: " + error.Code + " and the error message : " + error.Message);
                        servcieErrorsCodes.AppendLine(error.Code);
                    }

                    output.ErrorCode = ServiceDto<InitialFundingResponseDto>.ErrorCodes.ServiceError;
                    output.ErrorDescription = "Funding Service response error is : " + servcieErrors.ToString();
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    _providerLogFactory.SaveServiceLog(log);
                    return output;
                }
                output.Output = fundingServiceResponse;
                output.ErrorCode = ServiceDto<InitialFundingResponseDto>.ErrorCodes.Success;
                output.ErrorDescription = "Success";
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = output.ErrorDescription;
                _providerLogFactory.SaveServiceLog(log);
                return output;
            }
            catch (Exception ex)
            {
                output.ErrorCode = ServiceDto<InitialFundingResponseDto>.ErrorCodes.ServiceException;
                output.ErrorDescription = ex.ToString();
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = ex.ToString();
                _providerLogFactory.SaveServiceLog(log);
                return output;
            }
        }

        #endregion

        #region Get Funding Service
        protected override ServiceDto<FundingResponseDto> SubmitFundingRequest(FundingRequestDto request, string userId, string channel, string externalId)
        {
            var log = _providerLogFactory.InitServiceLog(Provider);
            ServiceDto<FundingResponseDto> output = new ServiceDto<FundingResponseDto>();
            try
            {
                log.ReferenceId = request.ReferenceId;
                log.ExternalId = externalId;
                log.Request = JsonConvert.SerializeObject(request);
                log.Method = "GetFunding";
                log.ProviderId = Provider.Id;
                log.ProviderName = Provider.Key;
                log.CreateUser = userId;
                log.Channel = channel;
                log.ServiceUrl = Provider.QuotaionUrl;
                _utilities.InitiateSslTrust();
                Task<HttpResponseMessage> postTask = _httpClient.PostAsync(Provider.QuotaionUrl, request, Provider.Token, authorizationMethod: "Bearer");

                DateTime dtBeforeCalling = DateTime.Now;
                postTask.Wait();
                DateTime dtAfterCalling = DateTime.Now;
                log.ServiceResponseTimeInSeconds = dtAfterCalling.Subtract(dtBeforeCalling).Seconds.ToString();
                HttpResponseMessage response = postTask.Result;
                if (response == null)
                {
                    output.ErrorCode = ServiceDto<FundingResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response is null";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    _providerLogFactory.SaveServiceLog(log);
                    return output;
                }
                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    output.ErrorCode = ServiceDto<FundingResponseDto>.ErrorCodes.ServiceError;
                    output.ErrorDescription = "Service returned bad request.";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    _providerLogFactory.SaveServiceLog(log);
                    return output;
                }
                if (response.Content == null)
                {
                    output.ErrorCode = ServiceDto<FundingResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response.Content is Null";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    log.Response = JsonConvert.SerializeObject(response);
                    _providerLogFactory.SaveServiceLog(log);
                    return output;
                }
                if (string.IsNullOrEmpty(response.Content.ReadAsStringAsync().Result))
                {
                    output.ErrorCode = ServiceDto<FundingResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response.Content.ReadAsStringAsync().Result is null";
                    log.ErrorCode = output.ErrorCode.ToString(); ;
                    log.ErrorDescription = output.ErrorDescription;
                    log.Response = JsonConvert.SerializeObject(response);
                    _providerLogFactory.SaveServiceLog(log);
                    return output;
                }
                log.Response = response.Content.ReadAsStringAsync().Result;
                var responseModel = JsonConvert.DeserializeObject(log.Response);
                var fundingServiceResponse = JsonConvert.DeserializeObject<FundingResponseDto>(response.Content.ReadAsStringAsync().Result);
                if (fundingServiceResponse != null && fundingServiceResponse.Errors != null &&
                    fundingServiceResponse.Errors.Count > 0)
                {
                    StringBuilder servcieErrors = new StringBuilder();
                    StringBuilder servcieErrorsCodes = new StringBuilder();
                    foreach (var error in fundingServiceResponse.Errors)
                    {
                        servcieErrors.AppendLine("Error Code: " + error.Code + " and the error message : " + error.Message);
                        servcieErrorsCodes.AppendLine(error.Code);
                    }

                    output.ErrorCode = ServiceDto<FundingResponseDto>.ErrorCodes.ServiceError;
                    output.ErrorDescription = "Funding Service response error is : " + servcieErrors.ToString();
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    _providerLogFactory.SaveServiceLog(log);
                    return output;
                }
                output.Output = fundingServiceResponse;
                output.ErrorCode = ServiceDto<FundingResponseDto>.ErrorCodes.Success;
                output.ErrorDescription = "Success";
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = output.ErrorDescription;
                _providerLogFactory.SaveServiceLog(log);
                return output;
            }
            catch (Exception ex)
            {
                output.ErrorCode = ServiceDto<FundingResponseDto>.ErrorCodes.ServiceException;
                output.ErrorDescription = ex.ToString();
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = ex.ToString();
                _providerLogFactory.SaveServiceLog(log);
                return output;
            }
        }

        #endregion

        #region Final Approval Service
        protected override ServiceDto<FinalApprovalResponseDto> SubmitFinalApprovalRequest(FinalApprovalRequestDto request, string userId, string channel, string externalId)
        {
            var log = _providerLogFactory.InitServiceLog(Provider);
            ServiceDto<FinalApprovalResponseDto> output = new ServiceDto<FinalApprovalResponseDto>();
            HttpResponseMessage response = new HttpResponseMessage();
            DateTime dtBeforeCalling = DateTime.Now;
            try
            {
                

                log.ExternalId = externalId;
                log.Request = JsonConvert.SerializeObject(request);
                log.Method = "SubmitFinalApprovalRequest";
                log.ProviderId = Provider.Id;
                log.ProviderName = Provider.Key;
                log.ReferenceId = request.ReferenceId;
                log.CreateUser = userId;
                log.CreateDate = DateTime.Now;
                log.Channel = channel;
                log.ServiceUrl = Provider.ApprovalUrl;

                _utilities.InitiateSslTrust();

                Task<HttpResponseMessage> postTask = this._httpClient.PostAsync(Provider.ApprovalUrl, request, Provider.Token, authorizationMethod: "Bearer");
                postTask.Wait();
                log.ServiceResponseTimeInSeconds =DateTime.Now .Subtract(dtBeforeCalling).Seconds.ToString();

                response = postTask.Result;
                if (response == null)
                {
                    output.ErrorCode = ServiceDto<FinalApprovalResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response is null";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    _providerLogFactory.SaveServiceLog(log);
                    return output;
                }

                if (response.Content == null)
                {
                    output.ErrorCode = ServiceDto<FinalApprovalResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response.Content is Null";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    log.Response = JsonConvert.SerializeObject(response);
                    _providerLogFactory.SaveServiceLog(log);
                    return output;
                }

                if (string.IsNullOrEmpty(response.Content.ReadAsStringAsync().Result))
                {
                    output.ErrorCode = ServiceDto<FinalApprovalResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response.Content.ReadAsStringAsync().Result is null";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    log.Response = JsonConvert.SerializeObject(response);
                    _providerLogFactory.SaveServiceLog(log);
                    return output;
                }

                log.Response = response.Content.ReadAsStringAsync().Result;

                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    output.ErrorCode = ServiceDto<FinalApprovalResponseDto>.ErrorCodes.ServiceError;
                    output.ErrorDescription = "Service returned bad request.";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    _providerLogFactory.SaveServiceLog(log);
                    return output;
                }

                var responseModel = JsonConvert.DeserializeObject(log.Response);
                var fundingServiceResponse = JsonConvert.DeserializeObject<FinalApprovalResponseDto>(log.Response);
                if (fundingServiceResponse != null && fundingServiceResponse.Errors != null &&
                    fundingServiceResponse.Errors.Count > 0)
                {
                    StringBuilder servcieErrors = new StringBuilder();
                    StringBuilder servcieErrorsCodes = new StringBuilder();
                    foreach (var error in fundingServiceResponse.Errors)
                    {
                        servcieErrors.AppendLine("Error Code: " + error.Code + " and the error message : " + error.Message);
                        servcieErrorsCodes.AppendLine(error.Code);
                    }

                    output.ErrorCode = ServiceDto<FinalApprovalResponseDto>.ErrorCodes.ServiceError;
                    output.ErrorDescription = "Funding Service response error is : " + servcieErrors.ToString();
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    _providerLogFactory.SaveServiceLog(log);
                    return output;
                }

                output.Output = fundingServiceResponse;
                output.ErrorCode = ServiceDto<FinalApprovalResponseDto>.ErrorCodes.Success;
                output.ErrorDescription = "Success";
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = output.ErrorDescription;
                _providerLogFactory.SaveServiceLog(log);
                return output;
            }
            catch (Exception ex)
            {
                output.ErrorCode = ServiceDto<FinalApprovalResponseDto>.ErrorCodes.ServiceException;
                output.ErrorDescription = ex.ToString();
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = ex.ToString();
                log.ServiceResponseTimeInSeconds = DateTime.Now.Subtract(dtBeforeCalling).Seconds.ToString();
                _providerLogFactory.SaveServiceLog(log);
                return output;
            }
        }
        #endregion

        #region Submit Attachment
        protected override ServiceDto<SubmitAttachmentsResponseDto> SubmitAttachmentsRequest(SubmitAttachmentsRequestDto request, string userId, string channel, string externalId)
        {
            var log = _providerLogFactory.InitServiceLog(Provider);
            ServiceDto<SubmitAttachmentsResponseDto> output = new ServiceDto<SubmitAttachmentsResponseDto>();
            try
            {
                log.ReferenceId = request.ReferenceId;
                log.ExternalId = externalId;
                log.Request = JsonConvert.SerializeObject(request);
                log.Method = "SubmitAttachments";
                log.ProviderId = Provider.Id;
                log.ProviderName = Provider.Key;
                log.CreateUser = userId;
                log.Channel = channel;
                log.ServiceUrl = Provider.SubmitAttachmentUrl;
                _utilities.InitiateSslTrust();
                Task<HttpResponseMessage> postTask = _httpClient.PostAsync(Provider.SubmitAttachmentUrl, request, Provider.Token, authorizationMethod: "Bearer");

                DateTime dtBeforeCalling = DateTime.Now;
                postTask.Wait();
                DateTime dtAfterCalling = DateTime.Now;
                log.ServiceResponseTimeInSeconds = dtAfterCalling.Subtract(dtBeforeCalling).Seconds.ToString();
                HttpResponseMessage response = postTask.Result;
                if (response == null)
                {
                    output.ErrorCode = ServiceDto<SubmitAttachmentsResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response is null";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    _providerLogFactory.SaveServiceLog(log);
                    return output;
                }
                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    output.ErrorCode = ServiceDto<SubmitAttachmentsResponseDto>.ErrorCodes.ServiceError;
                    output.ErrorDescription = "Service returned bad request.";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    _providerLogFactory.SaveServiceLog(log);
                    return output;
                }
                if (response.Content == null)
                {
                    output.ErrorCode = ServiceDto<SubmitAttachmentsResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response.Content is Null";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    log.Response = JsonConvert.SerializeObject(response);
                    _providerLogFactory.SaveServiceLog(log);
                    return output;
                }
                if (string.IsNullOrEmpty(response.Content.ReadAsStringAsync().Result))
                {
                    output.ErrorCode = ServiceDto<SubmitAttachmentsResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response.Content.ReadAsStringAsync().Result is null";
                    log.ErrorCode = output.ErrorCode.ToString(); ;
                    log.ErrorDescription = output.ErrorDescription;
                    log.Response = JsonConvert.SerializeObject(response);
                    _providerLogFactory.SaveServiceLog(log);
                    return output;
                }
                log.Response = response.Content.ReadAsStringAsync().Result;
                var responseModel = JsonConvert.DeserializeObject(log.Response);
                var fundingServiceResponse = JsonConvert.DeserializeObject<SubmitAttachmentsResponseDto>(response.Content.ReadAsStringAsync().Result);
                if (fundingServiceResponse != null && fundingServiceResponse.Errors != null &&
                    fundingServiceResponse.Errors.Count > 0)
                {
                    StringBuilder servcieErrors = new StringBuilder();
                    StringBuilder servcieErrorsCodes = new StringBuilder();
                    foreach (var error in fundingServiceResponse.Errors)
                    {
                        servcieErrors.AppendLine("Error Code: " + error.Code + " and the error message : " + error.Message);
                        servcieErrorsCodes.AppendLine(error.Code);
                    }

                    output.ErrorCode = ServiceDto<SubmitAttachmentsResponseDto>.ErrorCodes.ServiceError;
                    output.ErrorDescription = "Funding Service response error is : " + servcieErrors.ToString();
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    _providerLogFactory.SaveServiceLog(log);
                    return output;
                }
                output.Output = fundingServiceResponse;
                output.ErrorCode = ServiceDto<SubmitAttachmentsResponseDto>.ErrorCodes.Success;
                output.ErrorDescription = "Success";
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = output.ErrorDescription;
                _providerLogFactory.SaveServiceLog(log);
                return output;
            }
            catch (Exception ex)
            {
                output.ErrorCode = ServiceDto<SubmitAttachmentsResponseDto>.ErrorCodes.ServiceException;
                output.ErrorDescription = ex.ToString();
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = ex.ToString();
                _providerLogFactory.SaveServiceLog(log);
                return output;
            }
        }

        #endregion


    }
}
