using CREDIT.Integration.Core.UnitOfWork;
using Newtonsoft.Json;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using CREDIT.Integration.Core.Entities.Logging;
using System.Text;
using CREDIT.Integration.Core.Helpers;
using CREDIT.Integration.Core;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee.OutPut;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee.Input;
using MediatR;
using CREDIT.Integration.Core.Inegration;
using Refit;
using CREDIT.Integration.Core.Entities.Integeration.Elm;
using CREDIT.Integration.Core.Global;
using CREDIT.Integration.Core.Enum;
using System.Net;
using Microsoft.AspNetCore.Hosting;
using CREDIT.Integration.Infrastructure.Service;

namespace CREDIT.Integration.Infrastructure.Integration.Elm
{
    public class DakhleeWebClient : IDakhleeWebClient
    {
        private readonly AppSettingsConfiguration settings;
        private readonly IDakhleeHttp _dakhleeHttp;
        private readonly IElmAuthHttp _elmAuthHttp;
        private readonly IUnitOfWork unitOfWork;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IMediator _mediator;
        private readonly IUtilities _utilities;
        private DakhleeSecretsDTO _secrets;
        private static readonly object _secretsLock = new object();

        public DakhleeWebClient(
            AppSettingsConfiguration appSettingsConfiguration, 
            IDakhleeHttp dakhleeHttp,
            IElmAuthHttp elmAuthHttp,
            IUnitOfWork unitOfWork,
            IWebHostEnvironment hostingEnvironment,
            IMediator mediator,
            IUtilities utilities)
        {
            this.settings = appSettingsConfiguration;
            this._dakhleeHttp = dakhleeHttp;
            this._elmAuthHttp = elmAuthHttp;
            this.unitOfWork = unitOfWork;
            this._hostingEnvironment = hostingEnvironment;
            this._mediator = mediator;
            this._utilities = utilities;
        }
        private DakhleeSecretsDTO LoadDakhleeSecrets()
        {
            if (_secrets != null)
                return _secrets;

            lock (_secretsLock)
            {
                if (_secrets != null)
                    return _secrets;

                try
                {
                    // Service identifiers MUST come from file only (no appsettings fallback)
                    // Other settings (ClientId, ClientSecret, TokenUrl) come from appsettings with file as fallback
                    
                    // Priority 1: Load service identifiers from file (required)
                    string secretsFilePath = settings.DakhleeSettings.SecretsFilePath;
                    
                    DakhleeSecretsDTO fileSecrets = null;
                    if (File.Exists(secretsFilePath))
                    {
                        var jsonContent = File.ReadAllText(secretsFilePath);
                        fileSecrets = JsonConvert.DeserializeObject<DakhleeSecretsDTO>(jsonContent);
                        
                        if (fileSecrets == null)
                        {
                            throw new Exception($"Failed to deserialize Dakhli secrets from: {secretsFilePath}");
                        }
                    }
                    
                    // Priority 2: Build secrets object - service identifiers from file, rest from appsettings with file fallback
                    _secrets = new DakhleeSecretsDTO
                    {
                        // Service identifiers: ONLY from file (required)
                        GosiServiceIdentifier = fileSecrets?.GosiServiceIdentifier,
                        GovServiceIdentifier = fileSecrets?.GovServiceIdentifier,
                        
                        // Other settings: appsettings first, then file as fallback
                        ClientId = settings.DakhleeSettings.ClientId ?? fileSecrets?.ClientId,
                        ClientSecret = settings.DakhleeSettings.ClientSecret ?? fileSecrets?.ClientSecret
                    };
                    
                    // Validate required fields
                    if (string.IsNullOrEmpty(_secrets.ClientId) || string.IsNullOrEmpty(_secrets.ClientSecret))
                    {
                        throw new Exception("Dakhli ClientId and ClientSecret are required. Configure them in appsettings.json or DakhleeSecrets.json file");
                    }
                    
                    if (string.IsNullOrEmpty(_secrets.GosiServiceIdentifier) || string.IsNullOrEmpty(_secrets.GovServiceIdentifier))
                    {
                        throw new Exception($"Dakhli service identifiers (GosiServiceIdentifier, GovServiceIdentifier) are required and must be loaded from file: {secretsFilePath}");
                    }

                    return _secrets;
                }
                catch (Exception ex)
                {
                    throw new Exception($"Failed to load Dakhli secrets: {ex.Message}", ex);
                }
            }
        }

        private async Task<string> GetAccessToken(CancellationToken token)
        {
            var lastActiveToken = await unitOfWork.DakhleeToken.GetLastActiveToken(token);
            
            if (lastActiveToken == null || lastActiveToken.ExpiresAt <= DateTime.UtcNow.AddMinutes(5))
            {
                var dakhleeToken = await GetDakhleeToken(token);
                if (dakhleeToken == null || string.IsNullOrWhiteSpace(dakhleeToken.access_token))
                {
                    Serilog.Log.Error("Dakhlee: Failed to retrieve access token - token response is null or empty");
                    throw new AppException(ExceptionEnum.NotAuthorized, "Failed to retrieve Dakhlee access token");
                }
                return dakhleeToken.access_token;
            }
            
            if (string.IsNullOrWhiteSpace(lastActiveToken.Token))
            {
                Serilog.Log.Warning("Dakhlee: Cached token is empty, retrieving new token");
                var dakhleeToken = await GetDakhleeToken(token);
                if (dakhleeToken == null || string.IsNullOrWhiteSpace(dakhleeToken.access_token))
                {
                    Serilog.Log.Error("Dakhlee: Failed to retrieve access token - token response is null or empty");
                    throw new AppException(ExceptionEnum.NotAuthorized, "Failed to retrieve Dakhlee access token");
                }
                return dakhleeToken.access_token;
            }
            
            return lastActiveToken.Token;
        }

        private async Task<DakhleeTokenResponseDTO> GetDakhleeToken(CancellationToken cancellationToken)
        {
            var log = new DakhleeIntegration
            {
                CreateDate = DateTime.Now,
                Method = "GetDakhleeToken",
                UserAgent = _utilities.GetUserAgent(),
                ServerIP = _utilities.GetServerIP()
            };

            var secrets = LoadDakhleeSecrets();
            var clientId = secrets.ClientId;
            var clientSecret = secrets.ClientSecret;
            var authHeader = "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}"));

            var body = new Dictionary<string, string>
            {
                { "grant_type", "client_credentials" }
            };

            log.Request = JsonConvert.SerializeObject(new { grant_type = "client_credentials" });
            var timeBeforeCall = DateTime.Now;

            var response = await _elmAuthHttp.GetToken(authHeader, body);
            log.ServiceResponseTimeInSeconds = (DateTime.Now - timeBeforeCall).TotalSeconds.ToString();

            if (response.IsSuccessStatusCode && response.Content != null)
            {
                var tokenResponse = response.Content;
                
                // Validate token response
                if (string.IsNullOrWhiteSpace(tokenResponse.access_token))
                {
                    Serilog.Log.Error("Dakhlee: Token response received but access_token is null or empty");
                    throw new AppException(ExceptionEnum.NotAuthorized, "Dakhli token response is invalid: access_token is empty");
                }
                
                // Save token to database
                var accessToken = new DakhleeAccessToken
                {
                    CreatedAt = DateTime.UtcNow,
                    Token = tokenResponse.access_token.Trim(),
                    TokenType = tokenResponse.token_type ?? "Bearer",
                    Scope = tokenResponse.scope ?? string.Empty,
                    ExpiresAt = DateTime.UtcNow.AddSeconds(tokenResponse.expires_in)
                };

                await unitOfWork.DakhleeToken.AddAsync(accessToken, cancellationToken);
                await unitOfWork.CompleteAsync(cancellationToken);

                // Log success (mask sensitive token data)
                log.ErrorCode = "success";
                log.Response = JsonConvert.SerializeObject(new 
                { 
                    token_type = tokenResponse.token_type,
                    expires_in = tokenResponse.expires_in,
                    scope = tokenResponse.scope,
                    access_token = "***MASKED***"
                });
                _mediator.Publish(new IntegrationLogEvent(log), cancellationToken);

                return tokenResponse;
            }

            // Log error
            log.ErrorCode = "Authentication Dakhli Failed";
            if (response.Error != null && !string.IsNullOrEmpty(response.Error.Content))
            {
                log.Response = response.Error.Content;
            }
            _mediator.Publish(new IntegrationLogEvent(log), cancellationToken);

            HandleDakhleeError(response, "Token");
            return null; // This line should never be reached
        }

        public async Task<DakhleeResponseModel> GetClientDakhleeData(DakhleeInfoRequestModel request, CancellationToken token)
        {
            // This seems to be a mock or legacy method, keeping it for compatibility
            var response = new DakhleeResponseModel
            {
				PayMonth = "2020-01", 
				BasicSalary = 5000,
                NetSalary = 8000,
                TotalDeductions = 0,
                TotalAllownces = 0,
				AgencyEmploymentDate = new DateTime(2020, 1, 1), 
				BasicWage = 5000,
                HousingAllowance = 2000,
                OtherAllowance = 500,
                EmployerName = "Ministry Of HR",
                WorkingMonths = 100,
                EmploymentStatus = "Working",
                ClientId = request.ClientId,
                CompanyName = "Test",
                EducationCode = "1",
                EmployeeStatus = true,
                IsExpired = false,
                JobSectorCode = 1,
                JobPosition = "test",
                Totalcurrentloansdeduction = 700,
                IsGoverment = true,
            };
            return response;
        }

        public async Task<DakhleeGosiOutPutDTO> DakhleGosi(DakhleeInputDTO model, CancellationToken token)
        {
            if (settings.DakhleeSettings.IsFakeData || model.Nin == "2130635150" || model.Nin == "2592431460")
            {
                string jsonString = @"
                {
                  ""requestNumber"": ""31f3ff3d-8f39-426f-946c-894c6bfb82e0"",
                  ""message"": ""InformationRetreivedfromGOSI"",
                  ""employmentStatusInfo"": [
                    {
                      ""fullName"": ""محمدعبدالله"",
                      ""basicWage"": 60000.0,
                      ""housingAllowance"": 0.0,
                      ""otherAllowance"": 0.0,
                      ""employerName"": ""مؤسسةالكبارالتجارية(انشطة)"",
                      ""workingMonths"": ""124"",
                      ""employmentStatus"": ""نشيط""
                    }
                  ]
                }";
                return JsonConvert.DeserializeObject<DakhleeGosiOutPutDTO>(jsonString);
            }

            // Create log for GOSI API call
            var log = new DakhleeIntegration
            {
                CreateDate = DateTime.Now,
                Method = "DakhleGosi",
                ClientId = model.Nin,
                UserAgent = _utilities.GetUserAgent(),
                ServerIP = _utilities.GetServerIP()
            };

            var accessToken = await GetAccessToken(token);
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                throw new AppException(ExceptionEnum.NotAuthorized, "Dakhlee access token is empty or invalid");
            }
            
            var bearerToken = $"Bearer {accessToken.Trim()}";
            var secrets = LoadDakhleeSecrets();
            var serviceId = secrets.GosiServiceIdentifier; // Service identifier comes ONLY from file

            // Test data for GOSI from appsettings
            //ffk Commented for Production//
            string testCustomerId;
            if (settings.Environment.ToLower() == "testing" || model.Nin == "2130635150" || model.Nin == "2592431460")
             testCustomerId = settings.DakhleeSettings.TestCustomerId;
            else
             testCustomerId = model.Nin; 
            // Log request
            log.Request = JsonConvert.SerializeObject(new { customerId = testCustomerId, serviceIdentifier = serviceId });
            var timeBeforeCall = DateTime.Now;

            var response = await _dakhleeHttp.GetEmploymentStatus(bearerToken, serviceId, testCustomerId);
			//prod
			//var response = await _dakhleeHttp.GetEmploymentStatus(bearerToken, serviceId, model.Nin);

			log.ServiceResponseTimeInSeconds = (DateTime.Now - timeBeforeCall).TotalSeconds.ToString();

            if (response.IsSuccessStatusCode)
            {
                // Log success response
                log.ErrorCode = "success";//change
                log.Response = JsonConvert.SerializeObject(response.Content);
                _mediator.Publish(new IntegrationLogEvent(log), token);

                return response.Content;
            }

            // Log error
            log.ErrorCode = "Failed";
            if (response.Error != null && !string.IsNullOrEmpty(response.Error.Content))
            {
                log.Response = response.Error.Content;
            }
            _mediator.Publish(new IntegrationLogEvent(log), token);

            // Handle error according to Dakhli Integration Guide v2.0.2
            HandleDakhleeError(response, "GOSI Employment Status");
            return null; // This line should never be reached
        }

        public async Task<DakhleeGovernmentOutPutDTO> DakhleGovernment(DakhleeInputDTO model, CancellationToken token)
        {
            if (settings.DakhleeSettings.IsFakeData || model.Nin == "2130635150" || model.Nin == "2592431460")
            {
                string content = @"
                {
                  ""requestNumber"": ""b483787a-4c82-494e-a29c-540d69b4d5d2"",
                  ""message"": ""Informationretrievedfromgovernment"",
                  ""data"": [
                    {
                      ""personalInfo"": {
                        ""employeeNameAr"": ""سعد"",
                        ""employeeNameEn"": ""DQ""
                      },
                      ""employerInfo"": {
                        ""agencyCode"": ""041001000000"",
                        ""agencyName"": ""وزارةالمالية-الديوانالعام""
                      },
                      ""bankInfo"": {
                        ""accountNumber"": ""SA9350000000000523523523"",
                        ""bankCode"": ""AAAL"",
                        ""bankName"": ""SaudiHollandiBank""
                      },
                      ""employmentInfo"": {
                        ""employeeJobNumber"": ""900aa"",
                        ""employeeJobTitle"": ""SrTestEng"",
                        ""agencyEmploymentDate"": ""2018-10-10""
                      },
                      ""payslipInfo"": {
                        ""payMonth"": ""202008"",
                        ""basicSalary"": ""8000"",
                        ""totalAllownces"": ""100"",
                        ""totalDeductions"": ""100"",
                        ""netSalary"": ""8000""
                      }
                    }
                  ]
                }";
                return JsonConvert.DeserializeObject<DakhleeGovernmentOutPutDTO>(content);
            }

            // Create log for Government Payslips API call
            var log = new DakhleeIntegration
            {
                CreateDate = DateTime.Now,
                Method = "DakhleGovernment",
                ClientId = model.Nin,
                UserAgent = _utilities.GetUserAgent(),
                ServerIP = _utilities.GetServerIP()
            };

            var accessToken = await GetAccessToken(token);
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                throw new AppException(ExceptionEnum.NotAuthorized, "Dakhlee access token is empty or invalid");
            }
            
            var bearerToken = $"Bearer {accessToken.Trim()}";
            var secrets = LoadDakhleeSecrets();
            var serviceId = secrets.GovServiceIdentifier; // Service identifier comes ONLY from file

            //ffk Commented for Production//

            string testNationalNumber;
            string testBirthDate;
            if (settings.Environment.ToLower() == "testing" || model.Nin == "2130635150" || model.Nin == "2592431460")
            {
                testNationalNumber = settings.DakhleeSettings.TestNationalNumber;
                testBirthDate = settings.DakhleeSettings.TestBirthDate;
            }
            else
            {

                testNationalNumber = model.Nin; //settings.DakhleeSettings.TestNationalNumber;
                testBirthDate = model.BirthDate; //settings.DakhleeSettings.TestBirthDate;
            }
            // Log request
            log.Request = JsonConvert.SerializeObject(new 
            { 
                nationalNumber = testNationalNumber,
                birthDate = testBirthDate,
                dateType = "Hijri",
                requestReason = "loan",
                serviceIdentifier = serviceId
            });
            var timeBeforeCall = DateTime.Now;

            // Using hardcoded test data
            var response = await _dakhleeHttp.GetPayslips(
                bearerToken,
                serviceId,
                testNationalNumber,
                testBirthDate,
                "Hijri",
                "loan"
            );
            //prod
            //var response = await _dakhleeHttp.GetPayslips(
            //    bearerToken,
            //    serviceId,
            //    model.Nin,
            //    model.BirthDate,
            //    "Hijri",
            //    "loan"
            // );
            log.ServiceResponseTimeInSeconds = (DateTime.Now - timeBeforeCall).TotalSeconds.ToString();
            
            if (response.IsSuccessStatusCode)
            {
                // Log success response
                log.ErrorCode = "success";
                log.Response = JsonConvert.SerializeObject(response.Content);
                _mediator.Publish(new IntegrationLogEvent(log), token);

                return response.Content;
            }

            // Log error
            log.ErrorCode = "Failed";
            if (response.Error != null && !string.IsNullOrEmpty(response.Error.Content))
            {
                log.Response = response.Error.Content;
            }
            _mediator.Publish(new IntegrationLogEvent(log), token);

            HandleDakhleeError(response, "Government Payslips");
            return null; // This line should never be reached
        }


        private void HandleDakhleeError<T>(ApiResponse<T> response, string serviceName)
        {
            DakhleeErrorResponseDTO errorResponse = null;
            string errorMessage = $"Dakhli {serviceName} API error";

            if (response.Error != null && !string.IsNullOrEmpty(response.Error.Content))
            {
                try
                {
                    errorResponse = JsonConvert.DeserializeObject<DakhleeErrorResponseDTO>(response.Error.Content);
                }
				catch (Exception ex)
				{
					Serilog.Log.Warning(
						ex,
						"Failed to parse Dakhlee error response. Service: {ServiceName}, StatusCode: {StatusCode}, RawResponse: {RawResponse}",
						serviceName,
						response.StatusCode,
						response.Error.Content
					);
				}

			}

			var statusCode = response.StatusCode;
            if (errorResponse != null)
            {
                errorMessage = $"Dakhli {serviceName} API error (Status: {errorResponse.Status}, Code: {errorResponse.Code}): {errorResponse.Message}";
                if (!string.IsNullOrEmpty(errorResponse.RequestNumber))
                {
                    errorMessage += $" [RequestNumber: {errorResponse.RequestNumber}]";
                }
            }
            else if (response.Error != null && !string.IsNullOrEmpty(response.Error.Content))
            {
                errorMessage = $"Dakhli {serviceName} API error: {response.Error.Content}";
            }

            switch (statusCode)
            {
                case HttpStatusCode.Unauthorized: // 401 - Token expired | Invalid
                    throw new AppException(ExceptionEnum.NotAuthorized);

                case HttpStatusCode.BadRequest: // 400 - Bad Request, check the message
                case HttpStatusCode.UnprocessableEntity: // 422 - Unprocessable Entity, check the message
                    throw new AppException(ExceptionEnum.ModelNotValid);

                case HttpStatusCode.InternalServerError: // 500 - Internal Server Error
                default:
                    throw new AppException(errorMessage);
            }
        }
    }
}
