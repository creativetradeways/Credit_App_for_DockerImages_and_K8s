using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CREDIT.Core.Dto.Funding.Output;
using CREDIT.Core.Dto.Integraion;
using CREDIT.Core.Dto.Integraion.Approval;
using CREDIT.Core.Dto.Integraion.Attachment;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Lookups;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Enum;
using CREDIT.Core.Helpers;
using CREDIT.Core.Inegration.Funding;
using CREDIT.Core.UnitOfWork;
using Newtonsoft.Json;
using static System.Net.WebRequestMethods;

namespace CREDIT.Integeration.Application.Providers.Funding
{
    public class RestfulInsuranceProvider : FundingProvider
    {
        #region fields and ctor
        private readonly IHttpClient _httpClient;
        private readonly IUtilities _utilities;
        private readonly IFundingProviderLogFactory _providerLogFactory; 

        public RestfulInsuranceProvider(Provider provider,
            IUtilities utilities,
            IFundingProviderLogFactory providerLogFactory,
            IHttpClient httpClient ) : base(provider)
        {
            this._utilities = utilities;
            this._providerLogFactory = providerLogFactory;
            this._httpClient = httpClient; 
        }
        #endregion

        #region Get Funding Service
        protected override ServiceDto<InitialFundingResponseDto> SubmitInitialFundingRequest(InitialFundingRequestDto request, string userId, string channel, string externalId, ProductTypeEnum productType, CancellationToken token)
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
                string serviceUrl = "";
                switch (productType)
                {
                    case ProductTypeEnum.PersonalLoan:
                        {
                            serviceUrl = Provider.PLInitialQuotaionUrl;
                            log.Response = GetDummyResponse(); // "{\"referenceId\":\"bd06ererd4223sd\",\"statusCode\":\"0\",\"errors\":[],\"quotationNo\":\"58553362\",\"quotationExpiryDate\":\"2023-08-13\",\"maxLimitOfFinancing\":\"700000\",\"adminFees\":\"90\",\"loanStartDate\":\"2023-08-13\",\"loanEndDate\":\"2028-08-13\",\"annualInterest\":\"5\",\"amountFinancing\":\"200000\",\"totalAmountFinancing\":\"200090\",\"monthlyPayment\":\"4500\",\"profitRate\":\"8\",\"financePeriod\":\"5\",\"interestRateType\":\"true\",\"attachmentfromfinanceprovider\":[],\"attachmentToUploadByClient\":[{\"AttachmentCode\":\"1\",\"AttachmentNameAr\":\"test11\",\"AttachmentNameEn\":\"test11\"},{\"AttachmentCode\":\"2\",\"AttachmentNameAr\":\"test22\",\"AttachmentNameEn\":\"test22\"}],\"thereIsAccount\":\"true\",\"salaryAccount\":\"true\",\"requierdOpenAccount\":\"false\"}";
                        }
                        break;

                    case ProductTypeEnum.PropertyLoan:
                        {
                            serviceUrl = Provider.HLInitialQuotaionUrl;
                            //log.Response = "{\"referenceId\":\"bd06ererd4223sd\",\"statusCode\":\"1\",\"errors\":[],\"quotationNo\":\"58553362\",\"quotationExpiryDate\":\"2023-08-13\",\"maxLimitOfFinancing\":\"700000\",\"adminFees\":\"90\",\"loanStartDate\":\"2023-08-13\",\"loanEndDate\":\"2028-08-13\",\"annualInterest\":\"120\",\"amountFinancing\":\"200000\",\"totalAmountFinancing\":\"200090\",\"monthlyPayment\":\"4500\",\"profitRate\":\"8\",\"financePeriod\":\"5\",\"interestRateType\":\"true\",\"attachmentfromfinanceprovider\":[],\"attachmentToUploadByClient\":[],\"thereIsAccount\":\"true\",\"salaryAccount\":\"true\",\"requierdOpenAccount\":\"false\"}";
                            log.Response = GetDummyResponse();
                        }
                        break;

                    case ProductTypeEnum.CreditCard:
                        {
                            serviceUrl = Provider.CrdInitialQuotaionUrl;
                            log.Response = GetCreditDummyResponse();

                            //log.Response = "{\"ReferenceId\":\"126738e266f2c98\",\"StatusCode\":\"1\",\"Errors\":[],\"QuotationNo\":\"114455222\",\"QuotationExpiryDate\":\"2024-04-13\",\"FirstPayment\":\"2024-10-22\",\"AdminFees\":\"100\",\"LoanStartDate\":\"2024-07-13\",\"LoanEndDate\":\"2026-08-13\",\"InterestRateType\":\"true\",\"CreditCardFeatures\":\"1000نقطهترحيبية\",\"CreditCardType\":\"1\",\"CreditCardName\":\"CreditCard\",\"CreditCardDescription\":\"PlatiniumCreditCard\",\"ThereIsAccount\":\"true\",\"SalaryAccount\":\"true\",\"RequierdOpenAccount\":\"true\",\"CreditCardFees\":[{\"PercentageValue\":\"3\",\"FeesCode\":\"1\",\"FeesValue\":\"10\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"2\",\"FeesValue\":\"20\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"3\",\"FeesValue\":\"30\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"4\",\"FeesValue\":\"40\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"5\",\"FeesValue\":\"50\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"1\",\"FeesValue\":\"10\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"6\",\"FeesValue\":\"60\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"7\",\"FeesValue\":\"70\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"8\",\"FeesValue\":\"80\"},{\"PercentageValue\":\"3\",\"FeesCode\":\"9\",\"FeesValue\":\"90\"}],\"Attachmentfromfinanceprovider\":[{ ],\"AttachmentToUploadByClient\":[]}";                            
                        }
                        break;

                    case ProductTypeEnum.AutoLeasing:
                        {
                            serviceUrl = Provider.ALInitialQuotaionUrl;
                            //log.Response = "{\"ReferenceId\":\"126738e266f2c98\",\"StatusCode\":1,\"Errors\":[],\"QuotationNo\":\"114455222\",\"QuotationExpiryDate\":\"2024-04-13\",\"FirstPayment\":\"2024-10-22\",\"DownPayments\":\"1000\",\"FinalPayments\":\"2000\",\"MaxLimitOfFinancing\":\"200000\",\"AdminFees\":\"100\",\"LoanStartDate\":\"2024-07-13\",\"LoanEndDate\":\"2026-08-13\",\"AnnualInterest\":\"10\",\"AmountFinancing\":\"40000\",\"TotalAmountFinancing\":\"50000\",\"MonthlyPayment\":\"1500\",\"ProfitRate\":\"10\",\"FinancePeriod\":\"3\",\"InterestRateType\":\"true\",\"ThereIsAccount\":\"true\",\"SalaryAccount\":\"true\",\"RequierdOpenAccount\":\"true\",\"attachmentfromfinanceprovider\":[],\"AttachmentToUploadByClient\":[{\"AttachmentCode\":\"1\",\"AttachmentNameAr\":\"test.pdf\",\"AttachmentNameEn\":\"test.pdf\"}]}";                            
                            log.Response = GetDummyResponse();
                        }
                        break;
                }
                log.ServiceUrl = serviceUrl;
                //_utilities.InitiateSslTrust();
                //Task<HttpResponseMessage> postTask = _httpClient.PostAsync(serviceUrl, request, Provider.Token, authorizationMethod: "Bearer");
                //DateTime dtBeforeCalling = DateTime.Now;
                //postTask.Wait();
                //DateTime dtAfterCalling = DateTime.Now;
                //log.ServiceResponseTimeInSeconds = dtAfterCalling.Subtract(dtBeforeCalling).Seconds.ToString();
                //HttpResponseMessage response = postTask.Result;
                //if (response == null)
                //{
                //    output.ErrorCode = ServiceDto<InitialFundingResponseDto>.ErrorCodes.NullResponse;
                //    output.ErrorDescription = "response is null";
                //    log.ErrorCode = output.ErrorCode.ToString();
                //    log.ErrorDescription = output.ErrorDescription;
                //    Serilog.Log.Error(output.ErrorDescription);
                //    _providerLogFactory.SaveServiceLog(log);
                //    return output;
                //}
                //if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                //{
                //    output.ErrorCode = ServiceDto<InitialFundingResponseDto>.ErrorCodes.ServiceError;
                //    output.ErrorDescription = "Service returned bad request.";
                //    log.ErrorCode = output.ErrorCode.ToString();
                //    log.ErrorDescription = output.ErrorDescription;
                //    Serilog.Log.Error(output.ErrorDescription);
                //    _providerLogFactory.SaveServiceLog(log);
                //    return output;
                //}
                //if (response.Content == null)
                //{
                //    output.ErrorCode = ServiceDto<InitialFundingResponseDto>.ErrorCodes.NullResponse;
                //    output.ErrorDescription = "response.Content is Null";
                //    log.ErrorCode = output.ErrorCode.ToString();
                //    log.ErrorDescription = output.ErrorDescription;
                //    Serilog.Log.Error(output.ErrorDescription);
                //    log.Response = JsonConvert.SerializeObject(response);
                //    _providerLogFactory.SaveServiceLog(log);
                //    return output;
                //}
                //if (string.IsNullOrEmpty(response.Content.ReadAsStringAsync().Result))
                //{
                //    output.ErrorCode = ServiceDto<InitialFundingResponseDto>.ErrorCodes.NullResponse;
                //    output.ErrorDescription = "response.Content.ReadAsStringAsync().Result is null";
                //    log.ErrorCode = output.ErrorCode.ToString(); ;
                //    log.ErrorDescription = output.ErrorDescription;
                //    Serilog.Log.Error(output.ErrorDescription);
                //    log.Response = JsonConvert.SerializeObject(response);
                //    _providerLogFactory.SaveServiceLog(log);
                //    return output;
                //}
                //var responseModel = JsonConvert.DeserializeObject(log.Response);
                var fundingServiceResponse = JsonConvert.DeserializeObject<InitialFundingResponseDto>(log.Response);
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
                    Serilog.Log.Error(output.ErrorDescription);
                    _providerLogFactory.SaveServiceLog(log, token);
                    return output;
                }
                output.Output = fundingServiceResponse;
                output.ErrorCode = ServiceDto<InitialFundingResponseDto>.ErrorCodes.Success;
                output.ErrorDescription = "Success";
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = output.ErrorDescription;
                _providerLogFactory.SaveServiceLog(log, token);
                return output;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                output.ErrorCode = ServiceDto<InitialFundingResponseDto>.ErrorCodes.ServiceException;
                output.ErrorDescription = ex.ToString();
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = ex.ToString();
                _providerLogFactory.SaveServiceLog(log, token);
                return output;
            }
        }

        private static string GetDummyResponse()
        {
            var data = new FundingResponseDto
            {
                ReferenceId = "126738e266f2c98",
                StatusCode = StatusCodeEnum.Success,
                Errors = new List<ErrorDto>(),
                QuotationNo = "1144558899",
                QuotationExpiryDate = new System.DateTime(2024, 4, 13),
                MaxLimitOfFinancing = 2000000,
                AdminFees = 2000,
                LoanStartDate = new System.DateTime(2024, 7, 10),
                LoanEndDate = new System.DateTime(2026, 7, 10),
                AnnualInterest = 4,
                AmountFinancing = 80000,
                TotalAmountFinancing = 80000,
                MonthlyPayment = 1200,
                ProfitRate = 70,
                FinancePeriod = 9,
                InterestRateType = true,                

                Attachmentfromfinanceprovider = new List<AttachmentDto>
                                 {
                                    new AttachmentDto
                                    {
                                        AttachmentCode = 1,
                                        AttachmentFileName = "https://www.africau.edu/images/default/sample.pdf",
                                        AttachmentNameAr = "test.pdf",
                                        AttachmentNameEn = "test.pdf",
                                        AttachmentFile = null
                                    }
                                },
                AttachmentToUploadByClient = new List<AttachmentToUploadByClientOutPut>
                                 {
                                    new AttachmentToUploadByClientOutPut
                                    {
                                        AttachmentCode = AttachmentEnum.LoanProposal,
                                        AttachmentNameAr = "test11",
                                        AttachmentNameEn = "test11"
                                    },
                                    new AttachmentToUploadByClientOutPut
                                    {
                                        AttachmentCode = AttachmentEnum.LoanProposal,
                                        AttachmentNameAr = "test22",
                                        AttachmentNameEn = "test22"
                                    }
                                },
                ThereIsAccount = false,
                SalaryAccount = false,
                RequierdOpenAccount = true
            };
            string jsonString = JsonConvert.SerializeObject(data, Formatting.Indented);
            return jsonString;
        }
        private static string GetCreditDummyResponse()
        {
            var data = new FundingResponseDto
            {
                ReferenceId = "126738e266f2c98",
                StatusCode = StatusCodeEnum.Success,
                Errors = new List<ErrorDto>(),
                QuotationNo = "1144558899",
                QuotationExpiryDate = new System.DateTime(2024, 4, 13),
                MaxLimitOfFinancing = 2000000,
                AdminFees = 2000,
                LoanStartDate = new System.DateTime(2024, 7, 10),
                LoanEndDate = new System.DateTime(2026, 7, 10),
                AnnualInterest = 4,
                AmountFinancing = 80000,
                TotalAmountFinancing = 80000,
                MonthlyPayment = 1200,
                ProfitRate = 70,
                FinancePeriod = 9,
                InterestRateType = true,
                CreditCardType = 1,
                CreditCardFees = new List<FundingFeesDto>
                    {
                        new FundingFeesDto
                        {
                            PercentageValue = 3,
                            FeesCode = 1,
                            FeesValue = 10
                        }
                    },
                CreditCardName = "Test Card",
                CreditCardDescription = "Test Card Description",
                CreditCardFeatures = "Test Card Features",

                Attachmentfromfinanceprovider = new List<AttachmentDto>
                                 {
                                    new AttachmentDto
                                    {
                                        AttachmentCode = 1,
                                        AttachmentFileName = "https://www.africau.edu/images/default/sample.pdf",
                                        AttachmentNameAr = "test.pdf",
                                        AttachmentNameEn = "test.pdf",
                                        AttachmentFile = null
                                    }
                                },
                AttachmentToUploadByClient = new List<AttachmentToUploadByClientOutPut>
                                 {
                                    new AttachmentToUploadByClientOutPut
                                    {
                                        AttachmentCode = AttachmentEnum.LoanProposal,
                                        AttachmentNameAr = "test11",
                                        AttachmentNameEn = "test11"
                                    },
                                    new AttachmentToUploadByClientOutPut
                                    {
                                        AttachmentCode = AttachmentEnum.LoanProposal,
                                        AttachmentNameAr = "test22",
                                        AttachmentNameEn = "test22"
                                    }
                                },
                ThereIsAccount = false,
                SalaryAccount = false,
                RequierdOpenAccount = true
            };
            string jsonString = JsonConvert.SerializeObject(data, Formatting.Indented);
            return jsonString;
        }

        #endregion

        #region Get Funding Service
        protected async override Task<ServiceDto<FundingResponseDto>> SubmitFundingRequest(FundingRequestDto request, string userId, string channel, string externalId, ProductTypeEnum productType, CancellationToken token)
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
                string serviceUrl = "";
                switch (productType)
                {
                    case ProductTypeEnum.PersonalLoan:
                        serviceUrl = Provider.PLQuotaionUrl;
                        break;

                    case ProductTypeEnum.PropertyLoan:
                        serviceUrl = Provider.HLQuotaionUrl;
                        break;

                    case ProductTypeEnum.CreditCard:
                        serviceUrl = Provider.CrdQuotaionUrl;
                        break;

                    case ProductTypeEnum.AutoLeasing:
                        serviceUrl = Provider.ALQuotaionUrl;
                        break;
                }
                log.ServiceUrl = serviceUrl;
                _utilities.InitiateSslTrust();
                var postTask = await _httpClient.PostAsync(token , serviceUrl, request, Provider.Token, authorizationMethod: "Bearer");
                DateTime dtBeforeCalling = DateTime.Now;
                
                DateTime dtAfterCalling = DateTime.Now;
                log.ServiceResponseTimeInSeconds = dtAfterCalling.Subtract(dtBeforeCalling).Seconds.ToString();
                string response = postTask.Content.ReadAsStringAsync().Result;
                
                if (response == null)
                {
                    output.ErrorCode = ServiceDto<FundingResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response is null";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    _providerLogFactory.SaveServiceLog(log, token);
                    return output;
                }
                if (postTask.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    output.ErrorCode = ServiceDto<FundingResponseDto>.ErrorCodes.ServiceError;
                    output.ErrorDescription = "Service returned bad request.";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    _providerLogFactory.SaveServiceLog(log, token);
                    return output;
                }

                if (string.IsNullOrEmpty(response))
                {
                    output.ErrorCode = ServiceDto<FundingResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response.Content.ReadAsStringAsync().Result is null";
                    log.ErrorCode = output.ErrorCode.ToString(); ;
                    log.ErrorDescription = output.ErrorDescription;
                    log.Response = JsonConvert.SerializeObject(response);
                    _providerLogFactory.SaveServiceLog(log, token);
                    return output;
                }
                log.Response = response;
                Serilog.Log.Information("response: " + response);
                //var responseModel = JsonConvert.DeserializeObject(log.Response);
                var fundingServiceResponse = JsonConvert.DeserializeObject<FundingResponseDto>(response);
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
                    _providerLogFactory.SaveServiceLog(log, token);
                    return output;
                }
                fundingServiceResponse.ReferenceId = request.ReferenceId;
                output.Output = fundingServiceResponse;
                //output.ErrorCode = ServiceDto<FundingResponseDto>.ErrorCodes.Success;
                output.ErrorCode = 0;
                output.ErrorDescription = "Success";
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = output.ErrorDescription;
                _providerLogFactory.SaveServiceLog(log, token);
                return output;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                output.ErrorCode = ServiceDto<FundingResponseDto>.ErrorCodes.ServiceException;
                output.ErrorDescription = ex.ToString();
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = ex.ToString();
                _providerLogFactory.SaveServiceLog(log , token );
                return output;
            }
        }

        #endregion

        #region Final Approval Service
        protected override ServiceDto<FinalApprovalResponseDto> SubmitFinalApprovalRequest(FinalApprovalRequestDto request, string userId, string channel, string externalId, ProductTypeEnum productType, CancellationToken token)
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
                string serviceUrl = "";
                switch (productType)
                {
                    case ProductTypeEnum.PersonalLoan:
                        serviceUrl = Provider.PLApprovalUrl;
                        break;

                    case ProductTypeEnum.PropertyLoan:
                        serviceUrl = Provider.HLApprovalUrl;
                        break;

                    case ProductTypeEnum.CreditCard:
                        serviceUrl = Provider.CrdApprovalUrl;
                        break;

                    case ProductTypeEnum.AutoLeasing:
                        serviceUrl = Provider.AlApprovalUrl;
                        break;
                }
                log.ServiceUrl = serviceUrl;
                _utilities.InitiateSslTrust();
                Task<HttpResponseMessage> postTask = this._httpClient.PostAsync(token, serviceUrl, request, Provider.Token, authorizationMethod: "Bearer");
                postTask.Wait();
                log.ServiceResponseTimeInSeconds = DateTime.Now.Subtract(dtBeforeCalling).Seconds.ToString();

                response = postTask.Result;
                if (response == null)
                {
                    output.ErrorCode = ServiceDto<FinalApprovalResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response is null";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    _providerLogFactory.SaveServiceLog(log, token);
                    return output;
                }

                if (response.Content == null)
                {
                    output.ErrorCode = ServiceDto<FinalApprovalResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response.Content is Null";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    log.Response = JsonConvert.SerializeObject(response);
                    _providerLogFactory.SaveServiceLog(log, token);
                    return output;
                }

                if (string.IsNullOrEmpty(response.Content.ReadAsStringAsync().Result))
                {
                    output.ErrorCode = ServiceDto<FinalApprovalResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response.Content.ReadAsStringAsync().Result is null";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    log.Response = JsonConvert.SerializeObject(response);
                    _providerLogFactory.SaveServiceLog(log, token);
                    return output;
                }

                log.Response = response.Content.ReadAsStringAsync().Result;

                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    output.ErrorCode = ServiceDto<FinalApprovalResponseDto>.ErrorCodes.ServiceError;
                    output.ErrorDescription = "Service returned bad request.";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    _providerLogFactory.SaveServiceLog(log, token);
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
                    _providerLogFactory.SaveServiceLog(log, token);
                    return output;
                }

                output.Output = fundingServiceResponse;
                //output.ErrorCode = ServiceDto<FinalApprovalResponseDto>.ErrorCodes.Success;
                output.ErrorCode = 0;
                output.ErrorDescription = "Success";
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = output.ErrorDescription;
                _providerLogFactory.SaveServiceLog(log, token);
                return output;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());

                output.ErrorCode = ServiceDto<FinalApprovalResponseDto>.ErrorCodes.ServiceException;
                output.ErrorDescription = ex.ToString();
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = ex.ToString();
                log.ServiceResponseTimeInSeconds = DateTime.Now.Subtract(dtBeforeCalling).Seconds.ToString();
                _providerLogFactory.SaveServiceLog(log, token);
                return output;
            }
        }
        #endregion

        #region Submit Attachment
        protected override ServiceDto<SubmitAttachmentsResponseDto> SubmitAttachmentsRequest(SubmitAttachmentsRequestDto request, string userId, string channel, string externalId, ProductTypeEnum productType, CancellationToken token)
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

                string serviceUrl = "";
                switch (productType)
                {
                    case ProductTypeEnum.PersonalLoan:
                        serviceUrl = Provider.PLSubmitAttachmentUrl;
                        break;

                    case ProductTypeEnum.PropertyLoan:
                        serviceUrl = Provider.HLSubmitAttachmentUrl;
                        break;

                    case ProductTypeEnum.CreditCard:
                        serviceUrl = Provider.CrdSubmitAttachmentUrl;
                        break;

                    case ProductTypeEnum.AutoLeasing:
                        serviceUrl = Provider.ALSubmitAttachmentUrl;
                        break;
                }
                log.ServiceUrl = serviceUrl;
                _utilities.InitiateSslTrust();
                Task<HttpResponseMessage> postTask = _httpClient.PostAsync(token, serviceUrl, request, Provider.Token, authorizationMethod: "Bearer");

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
                    _providerLogFactory.SaveServiceLog(log  ,token);
                    return output;
                }
                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    output.ErrorCode = ServiceDto<SubmitAttachmentsResponseDto>.ErrorCodes.ServiceError;
                    output.ErrorDescription = "Service returned bad request.";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    _providerLogFactory.SaveServiceLog(log, token);
                    return output;
                }
                if (response.Content == null)
                {
                    output.ErrorCode = ServiceDto<SubmitAttachmentsResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response.Content is Null";
                    log.ErrorCode = output.ErrorCode.ToString();
                    log.ErrorDescription = output.ErrorDescription;
                    log.Response = JsonConvert.SerializeObject(response);
                    _providerLogFactory.SaveServiceLog(log, token);
                    return output;
                }
                if (string.IsNullOrEmpty(response.Content.ReadAsStringAsync().Result))
                {
                    output.ErrorCode = ServiceDto<SubmitAttachmentsResponseDto>.ErrorCodes.NullResponse;
                    output.ErrorDescription = "response.Content.ReadAsStringAsync().Result is null";
                    log.ErrorCode = output.ErrorCode.ToString(); ;
                    log.ErrorDescription = output.ErrorDescription;
                    log.Response = JsonConvert.SerializeObject(response);
                    _providerLogFactory.SaveServiceLog(log, token);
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
                    _providerLogFactory.SaveServiceLog(log, token);
                    return output;
                }
                output.Output = fundingServiceResponse;
                output.ErrorCode = ServiceDto<SubmitAttachmentsResponseDto>.ErrorCodes.Success;
                output.ErrorDescription = "Success";
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = output.ErrorDescription;
                _providerLogFactory.SaveServiceLog(log, token);
                return output;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());

                output.ErrorCode = ServiceDto<SubmitAttachmentsResponseDto>.ErrorCodes.ServiceException;
                output.ErrorDescription = ex.ToString();
                log.ErrorCode = output.ErrorCode.ToString();
                log.ErrorDescription = ex.ToString();
                _providerLogFactory.SaveServiceLog(log, token);
                return output;
            }
        }

        #endregion


    }
}
